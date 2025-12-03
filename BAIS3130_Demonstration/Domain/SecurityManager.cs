using BAIS3130_Demonstration.TechnicalServices;

namespace BAIS3130_Demonstration.Domain
{
    public class SecurityManager
    {
        public bool RegisterNewUser(User newUser)
        {
            bool Confirmation = false;

            Users UserManager = new();

            Confirmation = UserManager.CreateUser(newUser);

            return Confirmation;
        }

        public Domain.User FindExistingUser(string userName)
        {
            Users UserManager = new();

            User existingUser = UserManager.GetUser(userName);

            return existingUser;
        }
    }
}
