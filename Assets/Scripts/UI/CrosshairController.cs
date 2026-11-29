using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

using Image = UnityEngine.UI.Image;

public class CrosshairController : MonoBehaviour
{
    Image image;

    public enum CrosshairState
    {
        Idle,
        Interact,
        Danger,
        Hide
    }

    [SerializeField] CrosshairState state;

    [SerializeField] Color[] colors = {Color.white, Color.yellow, Color.red, new Color(1, 1, 1, 1)};
    [SerializeField] Vector3[] sizes = {Vector3.one, Vector3.one, Vector3.one, Vector3.one};
    // [SerializeField] Sprite[] sprites = new Sprite[4];

    void Start()
    {
        image = this.GetComponent<Image>();
    }

    // Temporary. Delete before building
    // void OnValidate()
    // {
    //     if (EditorApplication.isPlaying)
    //     {
    //         ChangeState(state);
    //     }
    // }

    void ChangeColor(Color newColor)
    {
        // Debug.Log($"Crosshair color: {image.color.ToString()} -> {newColor.ToString()}");
        image.color = newColor;
    }

    void ChangeSize(Vector3 newSize)
    {
        transform.localScale = newSize;
    }

    void ChangeSize(float newSize)
    {
        ChangeSize(new Vector3(newSize, newSize, newSize));
    }

    void ChangeImage(Sprite newSprite)
    {
        image.sprite = newSprite;
    }

    public void ChangeState(CrosshairState newState)
    {
        Debug.Log($"Crosshair state: {state.ToString()} ({(int) state}) -> {newState.ToString()} ({(int) newState})");
        switch(newState) 
        {
            case(CrosshairState.Idle):
                ChangeColor(colors[(int) newState]);
                ChangeSize(sizes[(int) newState]);
                break;

            case (CrosshairState.Interact):
                ChangeColor(colors[(int)newState]);
                ChangeSize(sizes[(int)newState]);
                break;

            case (CrosshairState.Danger):
                ChangeColor(colors[(int)newState]);
                ChangeSize(sizes[(int)newState]);
                break;

            case (CrosshairState.Hide):
                ChangeColor(colors[(int)newState]);
                ChangeSize(sizes[(int)newState]);
                break;

            default:
                Debug.LogError($"\"{newState.ToString()}\" is not a valid crosshair state! Maybe you forgot to create a switch case for it?");
                break;
        }
    }
}
