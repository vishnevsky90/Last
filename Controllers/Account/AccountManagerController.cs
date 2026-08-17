using AutoMapper;
using AwesomeNetwork.Data.Repository;
using AwesomeNetwork.Data.UoW;
using AwesomeNetwork.Extensions;
using AwesomeNetwork.Models;
using AwesomeNetwork.Models.Users;
using AwesomeNetwork.ViewModels;
using AwesomeNetwork.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AwesomeNetwork.Controllers.Account
{
    public class AccountManagerController : Controller
    {
        private IMapper _mapper;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IUnitOfWork _unitOfWork;

        public AccountManagerController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [Route("Login")]
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("MyPage", "AccountManager");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [Route("Login")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName,
                        model.Password,
                        model.RememberMe,
                        false
                    );

                    if (result.Succeeded)
                    {
                        return RedirectToAction("MyPage", "AccountManager");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Неправильный логин и (или) пароль");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Пользователь с таким email не найден");
                }
            }

            return View("~/Views/Home/Index.cshtml", new MainViewModel());
        }

        [Route("Logout")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        [Route("Profile")]
        [Route("Profile/{id?}")]
        public async Task<IActionResult> Profile(string id = null)
        {
            if (string.IsNullOrEmpty(id))
            {
                id = _userManager.GetUserId(User);
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound("Пользователь не найден");
            }

            var model = new UserViewModel(user);
            return View(model);
        }

        [Route("MyPage")]
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MyPage()
        {
            var user = await _userManager.GetUserAsync(User);

            var model = new UserViewModel(user);
            model.Friends = await GetAllFriend(model.User);

            return View("Profile", model);
        }

        [HttpGet]
        [Authorize]
        [Route("Edit")]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("Пользователь не найден");
            }

            var model = new UserEditViewModel
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                BirthDate = user.BirthDate,
                Email = user.Email,
                Image = user.AvatarUrl,
                Status = user.Status,
                About = user.About
            };

            return View(model);
        }

        [Authorize]
        [Route("Update")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    return NotFound("Пользователь не найден");
                }

                user.Convert(model);

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);

                    TempData["SuccessMessage"] = "Профиль успешно обновлен!";
                    return RedirectToAction("MyPage", "AccountManager");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View("Edit", model);
                }
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");
                return View("Edit", model);
            }
        }

        [HttpPost]
        [Authorize]
        [Route("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("Пользователь не найден");
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.MiddleName = model.MiddleName;
            user.BirthDate = model.BirthDate;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.AvatarUrl = model.AvatarUrl;
            user.Status = model.Status;
            user.About = model.About;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Профиль успешно обновлен!";
                return RedirectToAction("MyPage");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [Route("Generate")]
        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            var usergen = new GenerateUsers();
            var userlist = usergen.Populate(35);

            foreach (var user in userlist)
            {
                var result = await _userManager.CreateAsync(user, "123456");

                if (!result.Succeeded)
                    continue;
            }

            return RedirectToAction("Index", "Home");
        }

        private async Task<List<User>> GetAllFriend()
        {
            var user = await _userManager.GetUserAsync(User);
            var repository = _unitOfWork.GetRepository<Friend>() as FriendsRepository;
            return await repository.GetFriendsByUserAsync(user);
        }

        private async Task<SearchViewModel> CreateSearch(string search)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            var list = _userManager.Users.AsEnumerable().ToList();

            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(x => x.GetFullName().ToLower().Contains(search.ToLower())).ToList();
            }

            var friends = await GetAllFriend();

            var data = new List<UserWithFriendExt>();
            list.ForEach(x =>
            {
                var t = _mapper.Map<UserWithFriendExt>(x);
                t.IsFriendWithCurrent = friends.Any(y => y.Id == x.Id) || x.Id == currentUser.Id;
                data.Add(t);
            });

            var model = new SearchViewModel()
            {
                UserList = data,
                SearchQuery = search
            };

            return model;
        }

        [Route("UserList")]
        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> UserList(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                search = "";
            }

            var model = await CreateSearch(search);
            return View("UserList", model);
        }

        [Route("AddFriend")]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddFriend(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friend = await _userManager.FindByIdAsync(id);

            if (friend == null || currentUser.Id == friend.Id)
            {
                return RedirectToAction("UserList", "AccountManager");
            }

            var repository = _unitOfWork.GetRepository<Friend>() as FriendsRepository;
            await repository.AddFriendAsync(currentUser, friend);

            return RedirectToAction("MyPage", "AccountManager");
        }

        [Route("DeleteFriend")]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteFriend(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friend = await _userManager.FindByIdAsync(id);

            if (friend == null || currentUser.Id == friend.Id)
            {
                return RedirectToAction("UserList", "AccountManager");
            }

            var repository = _unitOfWork.GetRepository<Friend>() as FriendsRepository;
            await repository.DeleteFriendAsync(currentUser, friend);

            return RedirectToAction("MyPage", "AccountManager");
        }

        private async Task<List<User>> GetAllFriend(User user)
        {
            var repository = _unitOfWork.GetRepository<Friend>() as FriendsRepository;
            return await repository.GetFriendsByUserAsync(user);
        }

        private async Task<ChatViewModel> GenerateChat(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friend = await _userManager.FindByIdAsync(id);

            if (friend == null)
            {
                return null;
            }

            var repository = _unitOfWork.GetRepository<Message>() as MessageRepository;
            var messages = await repository.GetMessagesAsync(currentUser, friend);

            var model = new ChatViewModel()
            {
                You = currentUser,
                ToWhom = friend,
                History = messages.OrderBy(x => x.Id).ToList(),
            };

            return model;
        }

        [Route("Chat")]
        [HttpGet]
        public async Task<IActionResult> Chat()
        {
            var id = Request.Query["id"].ToString();

            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("MyPage", "AccountManager");
            }

            var model = await GenerateChat(id);
            if (model == null)
            {
                return NotFound("Пользователь не найден");
            }

            return View("Chat", model);
        }

        [Route("Chat")]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChatPost(string id)
        {
            var model = await GenerateChat(id);
            if (model == null)
            {
                return NotFound("Пользователь не найден");
            }

            return View("Chat", model);
        }

        [Route("NewMessage")]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> NewMessage(string id, ChatViewModel chat)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friend = await _userManager.FindByIdAsync(id);

            if (friend == null)
            {
                return NotFound("Пользователь не найден");
            }

            var repository = _unitOfWork.GetRepository<Message>() as MessageRepository;

            var item = new Message()
            {
                Sender = currentUser,
                Recipient = friend,
                Text = chat.NewMessage.Text,
            };
            await repository.CreateAsync(item);

            return RedirectToAction("Chat", new { id = id });
        }
    }
}