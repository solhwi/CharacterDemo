using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemoScene : MonoBehaviour
{
    [SerializeField] private CharacterResourceSystem resourceSystem;
	[SerializeField] private CharacterAssetComponent assetComponent;
    

    private IEnumerator Start()
    {
        yield return resourceSystem.PreLoadAssets();
        assetComponent.Refresh();
	}
}
