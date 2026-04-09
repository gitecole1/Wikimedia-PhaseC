using DAL;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication.DAL
{
    public class LikesRepository : Repository<Like>
    {
        public int CountByMedia(int mediaId)
        {
            return ToList().Count(l => l.MediaId == mediaId);
        }

        public List<User> UsersLikedBy(int mediaId)
        {
            var userIds = ToList()
                .Where(l => l.MediaId == mediaId)
                .Select(l => l.UserId)
                .Distinct();

            return userIds
                .Select(id => DB.Users.Get(id))
                .Where(u => u != null)
                .ToList();
        }

        public bool UserHasLiked(int mediaId, int userId)
        {
            return ToList().Any(l => l.MediaId == mediaId && l.UserId == userId);
        }

        public void Toggle(int mediaId, int userId)
        {
            var existing = ToList().FirstOrDefault(l => l.MediaId == mediaId && l.UserId == userId);
            if (existing != null)
            {
                Delete(existing.Id);
            }
            else
            {
                Add(new Like { MediaId = mediaId, UserId = userId });
            }
        }
    }
}