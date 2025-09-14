using Assignment_S01_EF.Contexts;

namespace Assignment_S01_EF
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using ITI_EFCore_DbContext context = new ITI_EFCore_DbContext();
            //context.Database.EnsureCreated();
            //context.SaveChanges();

        } 
    }
}
