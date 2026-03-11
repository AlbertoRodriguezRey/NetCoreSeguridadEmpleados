using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NetCoreSeguridadEmpleados.Features.Authorize
{
    public class AuthorizeEmpleadosAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //POR AHORA SOLAMENTE NOS INTERESA VALIDAR SI EXISTE O NO EL EMPLEADO
            var user = context.HttpContext.User;
            if (user.Identity.IsAuthenticated == false)
            {
                context.Result = GetRoute("Managed", "Login");
            }
            else
            {
                //COMPROBAMOS LOS ROLES, TENEMOS EN CUENTA MAYUSCULAS
                if (user.IsInRole("PRESIDENTE") == false && user.IsInRole("DIRECTOR") == false && user.IsInRole("ANALISTA") == false)
                {
                    context.Result = this.GetRoute("Managed", "ErrorAcceso");
                }
            }
        }

        //EN ALGUN MOMENTO TENDREMOS MAS REDIRECCIONES QUE SOLO
        //AL LOGIN, POR LO QUE CREAMOS UN METODO PARA REDIRECCIONAR A LA PAGINA QUE QUERAMOS
        private RedirectToRouteResult GetRoute(string controller, string action)
        {
            RouteValueDictionary ruta = new RouteValueDictionary(new
            {
                controller = controller,
                action = action
            });
            RedirectToRouteResult result = new RedirectToRouteResult(ruta);
            return result;
        }
    }
}
