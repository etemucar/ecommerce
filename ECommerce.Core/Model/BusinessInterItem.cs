using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class BusinessInterItem : ModelBase
    {
        public int BusinessInterId { get; set; }
        public string EntityType { get; set; }
        public int EntityId { get; set; }
        public string Role { get; set; } //CREATED	/ UPDATED / DELETED / MAIN_SUBJECT / RELATED / ADDED / REMOVED / NO_CHANGE

        public virtual BusinessInter BusinessInter { get; set; }

    }

}

               
