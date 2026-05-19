using LILITH.Core.Scenes;
using MainEngine;
using System.Drawing;

namespace LILITH.Core;


public class Game1 : HQ
{
    public Game1()
        : base("GO BANANAS", 1280, 720, true)
    {
    }

    protected override void Initialize()
    {
        base.Initialize(); 
        
        HQ.ChangeScene(new MainMenuScene());
    }
}
