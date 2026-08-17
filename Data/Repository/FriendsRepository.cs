using AwesomeNetwork.Models.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AwesomeNetwork.Data.Repository
{
    public class FriendsRepository : Repository<Friend>
    {
        public FriendsRepository(ApplicationDbContext db) : base(db)
        {
        }

        public async Task AddFriendAsync(User target, User friend)
        {
            var exists = await Set.AsQueryable()
                .FirstOrDefaultAsync(x => x.UserId == target.Id && x.CurrentFriendId == friend.Id);

            if (exists == null)
            {
                var item = new Friend()
                {
                    UserId = target.Id,
                    User = target,
                    CurrentFriend = friend,
                    CurrentFriendId = friend.Id,
                };

                await CreateAsync(item);
            }
        }

        public async Task<List<User>> GetFriendsByUserAsync(User target)
        {
            var friends = await Set
                .Include(x => x.CurrentFriend)
                .Include(x => x.User)
                .Where(x => x.User.Id == target.Id)
                .Select(x => x.CurrentFriend)
                .ToListAsync();

            return friends;
        }

        public async Task DeleteFriendAsync(User target, User friend)
        {
            var exists = await Set.AsQueryable()
                .FirstOrDefaultAsync(x => x.UserId == target.Id && x.CurrentFriendId == friend.Id);

            if (exists != null)
            {
                await DeleteAsync(exists);
            }
        }
    }
}