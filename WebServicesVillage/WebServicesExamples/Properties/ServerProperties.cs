using WebServicesExamples.DAO;

namespace WebServicesExamples.Properties
{
    public class ServerProperties
    {
        static ServerProperties? instance;

        public static ServerProperties Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ServerProperties();
                }
                return instance;
            }
        }

        //TODO CHANGE THIS TO USE LOCAL HOST AND CHANGE LAUNCHSETTINGS TOO
        public bool islocalHost = false;
    }
}
