using DAL;
using Models;
using System.Collections.Generic;
using System.Linq;
using WebApplication.DAL;



namespace Models
{
    public class MediasRepository : Repository<Media>
    {
        public List<string> MediasCategories()
        {
            List<string> Categories = new List<string>();
            foreach (Media media in ToList().OrderBy(m => m.Category))
            {
                if (Categories.IndexOf(media.Category) == -1)
                {
                    Categories.Add(media.Category);
                }
            }
            return Categories;
        }

        public List<User> MediasUsers()
        {
            List<User> users = new List<User>();
            foreach (Media media in ToList().OrderBy(m => m.OwnerId))
            {
                if (users.IndexOf(media.Owner) == -1)
                {
                    users.Add(media.Owner);
                }
            }
            return users;
        }

       private LikesRepository Likes => DB.Likes;

        public void ToggleLike(int mediaId, int userId)
        {
            Likes.Toggle(mediaId, userId);

            var media = Get(mediaId);
            if (media != null)
            {
                media.Like = Likes.CountByMedia(mediaId);
                Update(media);
            }
        }

        public void PopulateLikes(Media media, int currentUserId)
        {
            if (media == null) return;

            media.LikedBy = Likes.UsersLikedBy(media.Id);
            media.LikesCount = Likes.CountByMedia(media.Id);
            media.IsUserLiked = Likes.UserHasLiked(media.Id, currentUserId);
        }

        public void PopulateLikes(List<Media> medias, int currentUserId)
        {
            foreach (var media in medias)
            {
                PopulateLikes(media, currentUserId);
            }
        }
    }

}


