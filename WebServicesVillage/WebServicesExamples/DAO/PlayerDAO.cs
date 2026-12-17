using MySql.Data.MySqlClient;
using WebServicesExamples.Models;
using WebServicesExamples.Properties;

namespace WebServicesExamples.DAO
{
    // TODO UPDATE ALL MYSQL NAMES

    public class PlayerDAO
    {
        static PlayerDAO? instance;

        public static PlayerDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PlayerDAO();
                }
                return instance;
            }
        }

        private MySqlConnection connection;

        PlayerDAO()
        {
            //string connectionString = "SERVER=localhost; DATABASE=villagedefender; UID=root; PASSWORD=root";
            string connectionString = ServerProperties.Instance.islocalHost ? 
                "SERVER=localhost; DATABASE=villagedefender; UID=root; PASSWORD=root" :
                "SERVER=10.0.7.91; DATABASE=villagedefender; UID=root; PASSWORD=root";
            this.connection = new MySqlConnection(connectionString);
        }

        //CRUD
        //CREATE
        public bool AddPlayer(Player player)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO players (name, password) VALUES (@username, @password)";
                cmd.Parameters.AddWithValue("@username", player.Username);
                cmd.Parameters.AddWithValue("@password", player.Password);
                cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to add a new player.");
                connection.Close();

                return false;
            }

            return true;
        }

        //RESEARCH
        public Player? GetPlayerByUsername(string username)
        {
            Player? result = null;

            try
            {
                string query =
                    "Select id, name " +
                    "from players " +
                    "where name = @username";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@username", username);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = new Player();
                            result.Username = reader.GetString(0);
                            result.Password = reader.GetString(1);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to get the player with username: " + username + " from the DB.");
                    }
                }
                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to create get player request for username: " + username + ".");
                connection.Close();
            }

            return result;
        }

        public Player? GetPlayerByPlayerLogin(string username, string password)
        {
            Player? result = null;

            try
            {
                string query =
                    "Select id, name " +
                    "from players " +
                    "where name = @username AND password = @password";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = new Player();
                            result.Id = reader.GetUInt32(0);
                            result.Username = reader.GetString(1);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to get the player with username: " + username + " from the DB.");
                    }
                }
                connection.Close();
            }
            catch//(Exception e)
            {
                System.Diagnostics.Debug.WriteLine("Failed to create get player request for username: " + username + ".");
                connection.Close();
            }

            return result;
        }

        //UPDATE
        public bool UpdatePlayerName(string oldName, string newName)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "UPDATE players " +
                    "SET name = @newName " +
                    "WHERE name = @oldName";
                cmd.Parameters.AddWithValue("@oldName", oldName);
                cmd.Parameters.AddWithValue("@newName", newName);

                cmd.ExecuteNonQuery();
                connection.Close();
                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to update player with username: " + oldName + ".");
                connection.Close();

                return false;
            }
        }

        public bool UpdatePlayerPassword(string username, string oldPassword, string newPassword)
        {
            try
            {
                connection.Open();

                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "UPDATE players " +
                    "SET password = @newPassword " +
                    "WHERE name = @username AND password = @oldPassword";
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@oldPassword", oldPassword);
                cmd.Parameters.AddWithValue("@newPassword", newPassword);

                cmd.ExecuteNonQuery();
                connection.Close();
                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to update player with username: " + username + ".");
                connection.Close();

                return false;
            }
        }

        //DELETE
        public bool DeletePlayerWithUsername(string username)
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = connection.CreateCommand();
                cmd.CommandText =
                    "Delete From players " +
                    "WHERE name = @username";
                cmd.Parameters.AddWithValue("@username", username);
                cmd.ExecuteNonQuery();
                connection.Close();

                return true;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Failed to delete player with username: " + username + ".");
                connection.Close();

                return false;
            }
        }
    }
}
