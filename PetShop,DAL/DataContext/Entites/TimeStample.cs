namespace PetShop_DAL.DataContext.Entites
{
    public class TimeStample : Entity
    { 
        public DateTime CreatedAt { get; set; }


        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;

        //public string? CreatedBy { get; set; }
        //public string? UpdatedBy { get; set; }
    }

}
