using Rhino;
using Rhino.Commands;

namespace Rhino9MaterialBug
{
    public class ClearMaterialSphereCommand : Command
    {
        public override string EnglishName => "ClearCache";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            //disable our conduit and clear out all of our stuff
            Rhino9MaterialBugCommand.Conduit.Enabled = false;
            MaterialSphereConduit.ClearCache();
            doc.Views.Redraw();
            RhinoApp.WriteLine("Cleared the material sphere display conduit.");
            return Result.Success;
        }
    }
}
