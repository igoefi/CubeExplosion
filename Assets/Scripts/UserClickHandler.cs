using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class UserClickHandler : MonoBehaviour
{
    const float MaxDistance = 100;
    [SerializeField] LayerMask _cubeMask;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, MaxDistance, _cubeMask))
                hit.collider.GetComponent<Box>().OnClick();
        }
    }
}
