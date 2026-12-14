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

                cmd.CommandText = "INSERT INTO buildings(IdVillage, Type, Hp, PositionX, PositionY) VALUES (@IdVillage,@Type,@Hp,@PositionX, @PositionY)";
                
                cmd.Parameters.AddWithValue("@IdVillage", building.IdVillage);
                cmd.Parameters.AddWithValue("@Type", building.Type);
                cmd.Parameters.AddWithValue("@Hp", building.hp);
                cmd.Parameters.AddWithValue("@PositionX", building.positionX);
                cmd.Parameters.AddWithValue("@PositionY", building.positionY);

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

        // GET building BY ID 
        
        public Building GetBuildingById(int buildingId)
        {
            Building result = null;
            try
            {
                string query =
                    "Select Id, IdVillage, Type,Hp, PositionX, PositionY " +
                    "from buildings " +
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
                            result = new Building
                            {
                                IdVillage = reader.GetInt32(0),
                                //Type = reader.GetString(1),
                                hp = reader.GetInt32(2),
                                positionX = reader.GetInt32(3),
                                positionY = reader.GetInt32(4)
                            };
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

        // GET building LIST (la liste de tous les buildings)
        public List<Building> GetBuildingList()
        {
            List<Building> result = new List<Building>();

            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "SELECT Id, IdVillage, Type, Hp, Position " +
                    "FROM buildings ";
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            Building current = new Building();

                            current.IdVillage = reader.GetInt32(0);
                            //current.Type = reader.GetString(2);
                            current.hp = reader.GetInt32(2);
                            current.positionX = reader.GetInt32(3);
                            current.positionY = reader.GetInt32(4);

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
        public bool UpdateHpBuilding(Building building)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();
                cmd.CommandText =
                    "UPDATE buildings " +
                    "SET Hp = @Hp" +
                    "WHERE Hp = @Hp";

                cmd.Parameters.AddWithValue("@Hp", building.hp);

                cmd.ExecuteNonQuery();

                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to update Building with hp: " + building.hp);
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
                    "Delete From buildings " +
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
