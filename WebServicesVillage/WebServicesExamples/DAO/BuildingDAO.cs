using MySql.Data.MySqlClient;
using WebService.Models;
using WebServicesExamples.Properties;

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
            //string connectionString = "SERVER=localhost; DATABASE=villagedefender; UID=root; PASSWORD=root";
            string connectionString = ServerProperties.Instance.islocalHost ? 
                "SERVER=localhost; DATABASE=villagedefender; UID=root; PASSWORD=root" :
                "SERVER=10.0.7.91; DATABASE=villagedefender; UID=root; PASSWORD=root";
            this.connection = new MySqlConnection(connectionString);
        }

        public bool AddBuilding(Building building)
        {
            try
            {
                this.connection.Open();
                MySqlCommand cmd = this.connection.CreateCommand();

                cmd.CommandText = "INSERT INTO buildings(id_village, type, hp, pos_x, pos_y) VALUES (@IdVillage, @Type, @Hp, @PositionX, @PositionY)";

                cmd.Parameters.AddWithValue("@IdVillage", building.IdVillage);
                cmd.Parameters.AddWithValue("@Type", building.Type.ToString());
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
                    "SELECT id, id_village, type, hp, pos_x, pos_y " +
                    "FROM buildings " +
                    "WHERE id = @Id";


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
                                Id = reader.GetInt32(0),
                                IdVillage = reader.GetInt32(1),
                                Type = Enum.Parse<BatType>(reader.GetString(2)),
                                hp = reader.GetInt32(3),
                                positionX = reader.GetInt32(4),
                                positionY = reader.GetInt32(5)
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
                this.connection.Close();
            }
            return result;
        }

        public List<Building> GetBuildingsByVillageId(int villageId)
        {
            List<Building> result = new List<Building>();
            try
            {
                string query =
                    "SELECT id, id_village, type, hp, pos_x, pos_y " +
                    "FROM buildings " +
                    "WHERE id_village = @IdVillage";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@IdVillage", villageId);
                this.connection.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    try
                    {
                        while (reader.Read())
                        {
                            Building current = new Building
                            {
                                Id = reader.GetInt32(0),
                                IdVillage = reader.GetInt32(1),
                                Type = Enum.Parse<BatType>(reader.GetString(2)),
                                hp = reader.GetInt32(3),
                                positionX = reader.GetInt32(4),
                                positionY = reader.GetInt32(5)
                            };
                            result.Add(current);
                        }
                    }
                    catch
                    {
                        System.Diagnostics.Debug.WriteLine("fail to get the buildings for village id: " + villageId + " from the DB");
                    }
                }
                this.connection.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to create get buildings request for village id: " + villageId);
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
                    "SET hp = @Hp " +
                    "WHERE id = @Id";


                cmd.Parameters.AddWithValue("@Hp", building.hp);
                cmd.Parameters.AddWithValue("@Id", building.Id);

                cmd.ExecuteNonQuery();

                this.connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("fail to update Building with hp: " + building.hp);
                this.connection.Close();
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
                    "DELETE FROM buildings " +
                    "WHERE id = @buildingId";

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
