using Microsoft.AspNetCore.Mvc;
using WebService.Models;
using WebServicesExamples.DAO;

namespace WebServicesExamples.Controllers
{
    public class BuildingController : Controller
    {
        [HttpPost]
        [Route("PostBuilding")]
        public bool AddBuilding([FromBody] Building building)
        {
            return BuildingDAO.Instance.AddBuilding(building);
        }

        [HttpPost]
        [Route("PostBuilding/{buildingId}&{villageId}")]
        public bool AddBuildingForVillage(int buildingId, int villageId)
        {
            return BuildingDAO.Instance.AddBuildingForVillage(buildingId, villageId);
        }

        [HttpGet]
        [Route("GetBuildingByBuildingId/{buildingId}")]
        public IActionResult GetBuildingById(int buildingId)
        {
            Building result = BuildingDAO.Instance.GetBuildingById(buildingId);
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpGet]
        [Route("GetBuildingList")]
        public IActionResult GetBuildingList()
        {
            List<Building> result = BuildingDAO.Instance.GetBuildingList();
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpPut]
        [Route("PutBuilding")]
        public bool UpdateBuilding([FromBody] Building building)
        {
            return BuildingDAO.Instance.UpdateBuilding(building);
        }

        [HttpDelete]
        [Route("DeleteBuildingWithId/{buildingId}")]
        public bool DeleteBuildingWithId(int buildingId)
        {
            return BuildingDAO.Instance.DeleteBuildingWithId(buildingId);
        }

    }
}
