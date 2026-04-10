using DAL;
using Models;
using System.Collections.Generic;
using System.Linq;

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

    }

}


