using MySql.Data.MySqlClient;
using WebServicesExamples.Models;

namespace WebServicesExamples.DAO
{
    public class ResourcesDAO
    {
        static ResourcesDAO? instance;

        public static ResourcesDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ResourcesDAO();
                }
                return instance;
            }
        }

        private MySqlConnection connection;

        ResourcesDAO()
        {
            //TODO Change this if you want it working on your own pc
            string connectionString = "SERVER=10.0.7.91; DATABASE=villagedefender; UID=root; PASSWORD=root";
            this.connection = new MySqlConnection(connectionString);
        }

        //CRUD Resources only CRD
        //CREATE
        public bool AddResource(string name)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO resources (name) VALUES (@name)";
                cmd.Parameters.AddWithValue("@username", name);
                cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to add a new resource.");
                connection.Close();

                return false;
            }

            return true;
        }

        //RESEARCH
        public uint GetResourceIdByName(string name)
        {
            uint result = 0u;

            try
            {
                string query =
                    "Select id " +
                    "from resources " +
                    "where name = @name";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@name", name);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = reader.GetUInt32(0);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to get the resource with name: " + name + " from the DB.");
                    }
                }
                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to create get resource request for name: " + name + ".");
                connection.Close();
            }

            return result;
        }

        //DELETE
        public bool DeleterresourceWithName(string name)
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "Delete From resources " +
                    "WHERE name = @name";
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
                connection.Close();

                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to delete resource with name: " + name + ".");
                connection.Close();

                return false;
            }
        }

        //CRUD Playerresources
        //CREATE
        public bool AddPlayerresource(uint plrId, uint resourceId, int quantity)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO player_resources (id_player, id_resource, quantity) VALUES (@plrId, @resourceId, @quantity)";
                cmd.Parameters.AddWithValue("@plrId", plrId);
                cmd.Parameters.AddWithValue("@resourceId", resourceId);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to add a new resource.");
                connection.Close();

                return false;
            }

            return true;
        }

        //RESEARCH
        public uint GetresourceQuantByPlrIdRrcId(string name)
        {
            uint result = 0u;

            try
            {
                string query =
                    "Select id " +
                    "from resources " +
                    "where name = @name";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@name", name);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = reader.GetUInt32(0);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to get the resource with name: " + name + " from the DB.");
                    }
                }
                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to create get resource request for name: " + name + ".");
                connection.Close();
            }

            return result;
        }

        //UPDATE
        public uint UpdateresourceQuantByPlrIdRrcId(string name)
        {
            uint result = 0u;

            try
            {
                string query =
                    "Select id " +
                    "from resources " +
                    "where name = @name";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@name", name);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = reader.GetUInt32(0);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to get the resource with name: " + name + " from the DB.");
                    }
                }
                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to create get resource request for name: " + name + ".");
                connection.Close();
            }

            return result;
        }

        //DELETE
        public bool DeleterresourceByPlrIdRrcId(string name)
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "Delete From resources " +
                    "WHERE name = @name";
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
                connection.Close();

                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to delete resource with name: " + name + ".");
                connection.Close();

                return false;
            }
        }
    }
}
