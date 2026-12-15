using BepInEx;
using HarmonyLib;

namespace BetterTurning
{
	[BepInPlugin(Constants.GUID, Constants.Name, Constants.Version)]
	public class Plugin : BaseUnityPlugin
	{
        void OnEnable()
        {
            
        }

        void OnDisable()
        {

        }

        void Start()
		{
            GorillaTagger.OnPlayerSpawned(Initialized);
            new Harmony(Constants.GUID).PatchAll();;
		}

        void Initialized()
        {

        }

		void Update()
		{
			
		}
	}
}
