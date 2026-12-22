using Rhino;
using Rhino.Commands;
using Rhino.Display;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Input;
using System.Drawing;
using System.IO;

namespace Rhino9MaterialBug
{
    public class Rhino9MaterialBugCommand : Command
    {
        internal static readonly MaterialSphereConduit Conduit = new MaterialSphereConduit();


        public Rhino9MaterialBugCommand()
        {
            Instance = this;
        }

        public static Rhino9MaterialBugCommand Instance { get; private set; }

        public override string EnglishName => "MaterialSphere";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            //This command has the flicker where the environment mapping is not loaded intially 

            string environmentTexturePath = Path.Combine( Path.GetDirectoryName(typeof(Rhino9MaterialBugCommand).Assembly.Location), "Diamond.jpg");
            if (!File.Exists(environmentTexturePath))
            {
                RhinoApp.WriteLine("Unable to find the environment texture: {0}", environmentTexturePath);
                return Result.Failure;
            }

            //Create our initialMaterial and Sphere
            var displayMat = MaterialSphereConduit.CreateMaterial(environmentTexturePath);
            var sphere = new Sphere(Point3d.Origin, 3);

            //Add sphere to conduit and enable it
            Conduit.AddObjToDisplay(sphere.ToBrep(), displayMat);
            Conduit.Enabled = true;

            doc.Views.Redraw();
            return Result.Success;
        }
    }
}
