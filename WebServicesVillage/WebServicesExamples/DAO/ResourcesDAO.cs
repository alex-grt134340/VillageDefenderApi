using MySql.Data.MySqlClient;
using WebServicesExamples.Models;
using WebServicesExamples.Properties;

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
            string _sqlServer = ServerProperties.Instance.sqlServer;
            string connectionString = ServerProperties.Instance.islocalHost ?
                "SERVER=localhost; DATABASE=villagedefender; UID=root; PASSWORD=root" :
                "SERVER=" + _sqlServer + "; DATABASE=villagedefender; UID=root; PASSWORD=root";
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
        public bool DeleteResourceWithName(string name)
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

        //CRUD PlayerResources
        //CREATE
        public bool AddPlayerResource(PlayerResource playerResource)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO player_resources (id_player, id_resource, quantity) VALUES (@plrId, @resourceId, @quantity)";
                cmd.Parameters.AddWithValue("@plrId", playerResource.playerId);
                cmd.Parameters.AddWithValue("@resourceId", playerResource.resourceId);
                cmd.Parameters.AddWithValue("@quantity", playerResource.quantity);
                cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to add a new player resource quantity for player id: " + playerResource.playerId + " and resource id: " + playerResource.resourceId + " from the DB.");
                connection.Close();

                return false;
            }

            return true;
        }

        //RESEARCH
        public int GetPlayerResourceByPlrIdRsrcId(PlayerResource playerResource)
        {
            int result = -1;

            try
            {
                string query =
                    "Select quantity " +
                    "from player_resources " +
                    "where id_player = @plrId and id_resource = @rsrcId";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@plrId", playerResource.playerId);
                cmd.Parameters.AddWithValue("@rsrcId", playerResource.resourceId);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = reader.GetInt32(0);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to get the player resource quantity with player id: " + playerResource.playerId + " and resource id: " + playerResource.resourceId + " from the DB.");
                    }
                }
                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to create get player resource quantity for player id: " + playerResource.playerId + " and resource id: " + playerResource.resourceId + " from the DB.");
                connection.Close();
            }

            return result;
        }

        //UPDATE
        public bool UpdatePlayerResourceByPlrIdRsrcId(PlayerResource playerResource)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "UPDATE player_resources " +
                    "SET quantity = @quantity " +
                    "WHERE id_player = @plrId and id_resource = @rsrcId";
                cmd.Parameters.AddWithValue("@plrId", playerResource.playerId);
                cmd.Parameters.AddWithValue("@rsrcId", playerResource.resourceId);
                cmd.Parameters.AddWithValue("@quantity", playerResource.quantity);

                cmd.ExecuteNonQuery();
                connection.Close();
                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to update resource quantity with player id: " + playerResource.playerId + " and resource id: " + playerResource.resourceId + " from the DB.");
                connection.Close();

                return false;
            }
        }

        //DELETE
        public bool DeletePlayerResourceByPlrIdRsrcId(PlayerResource playerResource)
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "Delete From player_resources " +
                    "WHERE id_player = @plrId and id_resource = @rsrcId";
                cmd.Parameters.AddWithValue("@plrId", playerResource.playerId);
                cmd.Parameters.AddWithValue("@rsrcId", playerResource.resourceId);
                cmd.ExecuteNonQuery();
                connection.Close();

                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to delete resource quantity with player id: " + playerResource.playerId + " and resource id: " + playerResource.resourceId + " from the DB.");
                connection.Close();

                return false;
            }
        }
    }
}