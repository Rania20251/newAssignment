using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domin.Entittes
{
    public class Chat
    {


       
        public int Id { get; set; }

        public int FirstUserId { get; set; }
        public User FirstUser { get; set; }

        public int SecondUserId { get; set; }
        public User SecondUser { get; set; }

        public DateTime LastMessageDate { get; set; }

        public ICollection<ChatMessage> ChatMessages { get; set; }
    }
}
