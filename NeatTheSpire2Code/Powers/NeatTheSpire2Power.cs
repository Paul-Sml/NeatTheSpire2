using BaseLib.Abstracts;
using BaseLib.Extensions;
using NeatTheSpire2.NeatTheSpire2Code.Extensions;
using Godot;

namespace NeatTheSpire2.NeatTheSpire2Code.Powers;

public abstract class NeatTheSpire2Power : CustomPowerModel
{
    //Loads from NeatTheSpire2/images/powers/your_power.png
    public override string CustomPackedIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
        }
    }

    public override string CustomBigIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
        }
    }
}