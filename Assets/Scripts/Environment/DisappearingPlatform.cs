using UnityEngine;
using System.Threading.Tasks;


public class DisappearingPlatform : MonoBehaviour
{
    [SerializeField]
    private float _disappearOffset = 0.5f;
    [SerializeField]
    private float _appearTime = 0.5f;
    [SerializeField]
    private float _disappearTime = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _ = LoopDisappear();
    }

    private async Task LoopDisappear()
    {
        await Awaitable.WaitForSecondsAsync(_disappearOffset);
        while (true)
        {
            this.gameObject.SetActive(false);
            await Awaitable.WaitForSecondsAsync(_disappearTime);
            this.gameObject.SetActive(true);
            await Awaitable.WaitForSecondsAsync(_appearTime);
        }
    }
}
