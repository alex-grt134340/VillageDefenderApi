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
            string connectionString = "SERVER=localhost; DATABASE=villagedefender; UID=root; PASSWORD=root";
            //string connectionString = "SERVER=10.0.7.91; DATABASE=villagedefender; UID=root; PASSWORD=root";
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
                    "SELECT Id, Name, IdPlayer " +
                    "FROM villages " +
                    "WHERE IdPlayer = @playerId";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                this.connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = new Village();
                            result.Id = reader.GetInt32(0);
                            result.Name = reader.GetString(1);
                            result.IdPlayer = reader.GetInt32(2);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("fail to get the village for player id: " + playerId + " from the DB");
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

                cmd.CommandText = "SELECT Id, Name, IdPlayer FROM villages";

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            Village current = new Village();

                            current.Id = reader.GetInt32(0);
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
                    "SET Name = @Name " +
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
