using MySql.Data.MySqlClient;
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

                cmd.CommandText = "INSERT INTO players_villages(Id,IdPlayer,Name,Robustesse,Position,Type) VALUES (@Id,@IdPlayer,@Name,@Robustesse,@Position,@Type)";
                cmd.Parameters.AddWithValue("@Id", village.Id);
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

        // ADD VILLAGE FOR PLAYER (un joueur obtient un village -> ajout dans la table players_villages)
        public bool AddVillageForPlayer(int villageId, int playerId)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO players_villages(Id, IdPlayer) VALUES (@Id,@IdPlayer)";
                cmd.Parameters.AddWithValue("@Id", villageId);
                cmd.Parameters.AddWithValue("@IdPlayer", playerId);

                cmd.ExecuteNonQuery();
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("failed to add a new village in player");
                this.connection.Close();
                return false;
            }
            return true;
        }

        // GET VILLAGE BY ID 
        public Village GetVillageById(int villageId)
        {
            Village result = null;
            try
            {
                string query =
                    "Select Id, Name, IdPlayer, Robustesse, Position, Type " +
                    "from players_villages " +
                    "where id = @Id";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Id", villageId);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = new Village();
                            result.Id = reader.GetInt32(0);
                            result.IdPlayer = reader.GetInt32(1);
                            result.Name = reader.GetString(2);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("fail to get the village with id: " + villageId + " from the DB");
                    }
                }
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to create get village request for village id: " + villageId);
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

                cmd.CommandText = "SELECT Id, Name, IdPlayer, Robustesse, Position, Type " +
                    "FROM players_villages ";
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
                    "UPDATE players_villages " +
                    "SET Id = @Id , Name = @Name , IdPlayer = @IdPlayer , Robustesse = @Robustesse , Position = @Position , Type = @Type " +
                    "WHERE id = @Id";

                cmd.Parameters.AddWithValue("@Id", village.Id);
                cmd.Parameters.AddWithValue("@Name", village.Name);
                cmd.Parameters.AddWithValue("@IdPlayer", village.IdPlayer);

                cmd.ExecuteNonQuery();

                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to update Village with id: " + village.Id);
                return false;
            }
        }


        public bool DeleteVillageWithId(int villageId)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();
                cmd.CommandText =
                    "Delete From players_villages " +
                    "WHERE id = @villageId";

                cmd.Parameters.AddWithValue("@villageId", villageId);
                cmd.ExecuteNonQuery();
                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to delete village with id: " + villageId);
                return false;
            }
        }
    }
}
