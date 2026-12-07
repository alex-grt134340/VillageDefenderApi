using MySql.Data.MySqlClient;
using WebService.Models;

namespace WebServicesExamples.DAO
{
    public class BuildingDAO
    {
        private MySqlConnection connection;

        static BuildingDAO? instance;

        public static BuildingDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BuildingDAO();
                }
                return instance;
            }
        }

        public BuildingDAO()
        {
            string connectionString = "SERVER=localhost; DATABASE=video_game_db; UID=root; PASSWORD=root";
            this.connection = new MySqlConnection(connectionString);
        }

        public bool AddBuilding(Building building)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO buildings(Id,IdVillage,Type,Hp,Position) VALUES (@Id,@IdVillage,@Type,@Hp,@Position)";
                cmd.Parameters.AddWithValue("@Id", building.Id);
                cmd.Parameters.AddWithValue("@IdVillage", building.IdVillage);
                cmd.Parameters.AddWithValue("@Type", building.Type);
                cmd.Parameters.AddWithValue("@Hp", building.hp);
                cmd.Parameters.AddWithValue("@Position", building.Position);

                cmd.ExecuteNonQuery();
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("failed to add a new building");
                this.connection.Close();
                return false;
            }
            return true;
        }

        // ADD building FOR village (un village obtient un building -> ajout dans la table village)
        public bool AddBuildingForVillage(int villageId, int buildingId)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO village(Id, IdVillage) VALUES (@Id,@IdVillage)";
                cmd.Parameters.AddWithValue("@Id", villageId);
                cmd.Parameters.AddWithValue("@IdVillage", buildingId);

                cmd.ExecuteNonQuery();
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("failed to add a new building in village");
                this.connection.Close();
                return false;
            }
            return true;
        }

        // GET VILLAGE BY ID 
        public Building GetBuildingById(int buildingId)
        {
            Building result = null;
            try
            {
                string query =
                    "Select Id, IdVillage, Type,Hp, Position " +
                    "from building " +
                    "where id = @Id";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Id", buildingId);
                connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            result = new Building();
                            result.Id = reader.GetInt32(0);
                            result.IdVillage = reader.GetInt32(1);
                            //result.Type = reader.GetString(2);
                            result.hp = reader.GetInt32(3);
                            //result.Position = reader.GetString(4);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("fail to get the building with id: " + buildingId + " from the DB");
                    }
                }
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to create get building request for building id: " + buildingId);
            }
            return result;
        }

        // GET building LIST (la liste de tous les buildings avec leur nom)
        public List<Building> GetBuildingList()
        {
            List<Building> result = new List<Building>();

            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "SELECT Id, IdVillage, Type, Hp, Position " +
                    "FROM building ";
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            Building current = new Building();

                            current.Id = reader.GetInt32(0);
                            current.IdVillage = reader.GetInt32(1);
                            //current.Type = reader.GetString(2);
                            current.hp = reader.GetInt32(3);
                            //current.Position = reader.GetString(4);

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

        // UPDATE building
        public bool UpdateBuilding(Building building)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();
                cmd.CommandText =
                    "UPDATE building " +
                    "SET IdVillage = @IdVillage , Type = @Type , Hp = @Hp , Position = @Position " +
                    "WHERE Id = @Id";

                cmd.Parameters.AddWithValue("@Id", building.Id);
                cmd.Parameters.AddWithValue("@IdVillage", building.IdVillage);
                cmd.Parameters.AddWithValue("@Type", building.Type);
                cmd.Parameters.AddWithValue("@Hp", building.hp);
                cmd.Parameters.AddWithValue("@Position", building.Position);

                cmd.ExecuteNonQuery();

                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to update Building with id: " + building.Id);
                return false;
            }
        }


        public bool DeleteBuildingWithId(int buildingId)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();
                cmd.CommandText =
                    "Delete From building " +
                    "WHERE Id = @buildingId";

                cmd.Parameters.AddWithValue("@buildingId", buildingId);
                cmd.ExecuteNonQuery();
                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to delete building with id: " + buildingId);
                return false;
            }
        }
    }
}
