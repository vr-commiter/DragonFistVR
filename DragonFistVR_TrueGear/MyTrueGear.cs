using System.Threading;
using TrueGearSDK;
using System.Linq;


namespace MyTrueGear
{
    public class TrueGearMod
    {
        private static TrueGearPlayer _player = null;

        public TrueGearMod() 
        {
            _player = new TrueGearPlayer("1481780","Dragon Fist: VR Kung Fu");
            _player.PreSeekEffect("DefaultDamage");
            _player.Start();
        }    


        public void Play(string Event)
        { 
            _player.SendPlay(Event);
        }

    }
}
