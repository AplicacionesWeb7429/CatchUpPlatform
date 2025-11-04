using Microsoft.AspNetCore.Mvc.ApplicationModels;
using catchupplatform2.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

namespace catchupplatform2.Shared.Infrastructure.Interfaces.ASP.Configuration;

public class KebabCaseRouteNamingConvetion : IControllerModelConvention
{

    private static AttributeRouteModel? ReplaceControllerTemplate(SelectorModel selector, string name)
    {
        return selector.AttributeRouteModel!= null ? new AttributeRouteModel
        {
            Template = selector.AttributeRouteModel.Template?.Replace("[controller]", name.ToKebabCase())
        } : null;
    }

    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
        {
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
        }
        
        foreach (var selector in controller.Actions.SelectMany(a => a.Selectors))
        {
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
        }
    }

}