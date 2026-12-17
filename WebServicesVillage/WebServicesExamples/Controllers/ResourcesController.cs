using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebServicesExamples.DAO;
using WebServicesExamples.Models;

namespace WebServicesExamples.Controllers
{
    public class ResourcesController : Controller
    {
        //CRUD Resources only CRD
        //CREATE
        [HttpPost]
        [Route("/PostResource")]
        public int PostResource([FromBody] string resource)
        {
            uint? found = ResourcesDAO.Instance.GetResourceIdByName(resource);
            if (found != null)
            {
                return -1;
            }
            else
            {
                return ResourcesDAO.Instance.AddResource(resource) ? 1 : 0;
            }
        }

        //RESEARCH
        //[HttpGet]
        [HttpPost]
        [Route("/GetResourceId")]
        public IActionResult GetResourceId([FromBody] string resource)
        {
            uint? found = ResourcesDAO.Instance.GetResourceIdByName(resource);

            if (found != null)
            {
                return Ok(found);
            }

            return Ok(0u);
        }

        //DELETE
        [HttpDelete]
        [Route("/DeleteResource")]
        public int DeletePlayer([FromBody] string resource)
        {
            uint? found = ResourcesDAO.Instance.GetResourceIdByName(resource);

            if (found != null)
            {
                return ResourcesDAO.Instance.DeleteResourceWithName(resource) ? 1 : 0;
            }

            return -1;
        }

        //CRUD PlayerResources
        //CREATE
        [HttpPost]
        [Route("/PostPlayerResource")]
        public int PostPlayerResource([FromBody] PlayerResource playerResource)
        {
            int? found = ResourcesDAO.Instance.GetPlayerResourceByPlrIdRsrcId(playerResource);
            if (found != null)
            {
                return -1;
            }
            else
            {
                return ResourcesDAO.Instance.AddPlayerResource(playerResource) ? 1 : 0;
            }
        }

        //RESEARCH
        //Prof a dit de faire comme ca, (c'est deja le cas de le login du player)
        [HttpPost]
        [Route("/GetPlayerResource")]
        public IActionResult GetPlayerResource([FromBody] PlayerResource playerResource)
        {
            int found = ResourcesDAO.Instance.GetPlayerResourceByPlrIdRsrcId(playerResource);

            if (found != -1)
            {
                return Ok(found);
            }

            return Ok(-1);
        }

        //UPDATE
        [HttpPut]
        [Route("/PutPlayerResource")]
        public int PutPlayerResource([FromBody] PlayerResource playerResource)
        {
            int? found = ResourcesDAO.Instance.GetPlayerResourceByPlrIdRsrcId(playerResource);

            if (found != null)
            {
                return ResourcesDAO.Instance.UpdatePlayerResourceByPlrIdRsrcId(playerResource) ? 1 : 0;
            }
            else
            {
                return -1;
            }
        }

        //DELETE
        [HttpDelete]
        [Route("/DeletePlayerResource")]
        public int DeletePlayerResource([FromBody] PlayerResource playerResource)
        {
            int? found = ResourcesDAO.Instance.GetPlayerResourceByPlrIdRsrcId(playerResource);

            if (found != null)
            {
                return ResourcesDAO.Instance.DeletePlayerResourceByPlrIdRsrcId(playerResource) ? 1 : 0;
            }

            return -1;
        }
    }
}