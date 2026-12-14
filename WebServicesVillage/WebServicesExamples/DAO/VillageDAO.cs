using MySql.Data.MySqlClient;
using System.Xml.Linq;
using WebService.Models;

namespace WebServicesExamples.DAO
{
    public class VillageDAO
    {
        private MySqlConnection connection;

        static VillageDAO? instance;

        public static VillageDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new VillageDAO();
                }
                return instance;
            }
        }

        public VillageDAO()
        {
            string connectionString = "SERVER=localhost; DATABASE=video_game_db; UID=root; PASSWORD=root";
            this.connection = new MySqlConnection(connectionString);
        }

        //rajoute un village
        public bool AddVillage(Village village)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO villages(IdPlayer,Name) VALUES (@IdPlayer,@Name)";
                cmd.Parameters.AddWithValue("@IdPlayer", village.IdPlayer);
                cmd.Parameters.AddWithValue("@Name", village.Name);

                cmd.ExecuteNonQuery();
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("failed to add a new village");
                this.connection.Close();
                return false;
            }
            return true;
        }

        // GET VILLAGE BY ID 
        public Village GetVillageById(int playerId)
        {
            Village result = null;
            try
            {
                string query =
                    "SELECT Name, IdPlayer" +
                    "FROM villages "
                   + "INNER JOIN players on players.id = villages.IdPlayer "
                   + "WHERE players.id = @playerId";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@IdPlayer", playerId);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = new Village();
                            result.IdPlayer = playerId;
                            result.Name = reader.GetString(2);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("fail to get the player with id: " + playerId + " from the DB");
                    }
                }
                this.connection.Close();
            }
            catch (Exception ex)
            {
                this.connection.Close();
            }
            return result;
        }

        // GET village LIST (la liste de tous les villages avec leur nom)
        public List<Village> GetVillageList()
        {
            List<Village> result = new List<Village>();

            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "SELECT Name, IdPlayer" +
                    "FROM villages "
                   + "INNER JOIN players on players.id = villages.IdPlayer "
                   + "WHERE players.id = @playerId";



                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            Village current = new Village();

                            current.Name = reader.GetString(1);
                            current.IdPlayer = reader.GetInt32(2);

                            result.Add(current);
                        }
                    }
                    catch
                    {

                    }
                }
                this.connection.Close();
            }
            catch (Exception e)
            {
                this.connection.Close();
            }

            return result;
        }

        // UPDATE village
        public bool UpdateVillage(Village village)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();
                cmd.CommandText =
                    "UPDATE villages " +
                    "SET Name = @Name" +
                    "WHERE IdPlayer = @IdPlayer";

                cmd.Parameters.AddWithValue("@Name", village.Name);
                cmd.Parameters.AddWithValue("@IdPlayer", village.IdPlayer);

                cmd.ExecuteNonQuery();

                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                this.connection.Close();
                return false;
            }
        }


        public bool DeleteVillageWithId(int playerId)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();
                cmd.CommandText =
                    "Delete From villages " +
                    "WHERE IdPlayer = @IdPlayer";

                cmd.Parameters.AddWithValue("@IdPlayer", playerId);
                cmd.ExecuteNonQuery();
                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                this.connection.Close();
                return false;
            }
        }
    }
}
