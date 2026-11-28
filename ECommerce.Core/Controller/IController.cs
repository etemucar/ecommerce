using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Base;

namespace ECommerce.Core.Controller
{
    public interface IController<TDto> where TDto : DtoBase
    {
        Task<ActionResult<IList<TDto>>> Index();
        Task<ActionResult> Duzenle(int id);
        Task<ActionResult> Duzenle(int id, IFormCollection collection);
        Task<ActionResult> Sil(int id);
        Task<ActionResult> Sil(int id, IFormCollection collection);
    }
}