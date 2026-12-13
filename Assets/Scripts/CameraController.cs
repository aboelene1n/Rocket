using Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public GameObject player;
    [SerializeField] float minimumCourseWidth;
    [SerializeField] CinemachineVirtualCamera courseCamera;

    Vector3 offset;
    Camera view;
    float minimumHeight;

    void Awake()
    {
        view = GetComponent<Camera>();
        minimumHeight = view.orthographicSize;
        if (player != null)
            offset = transform.position - player.transform.position;
    }

    void Update()
    {
        if (minimumCourseWidth > 0f)
        {
            float size = Mathf.Max(minimumHeight, minimumCourseWidth * 0.5f / view.aspect);
            if (courseCamera != null)
                courseCamera.m_Lens.OrthographicSize = size;
            else
                view.orthographicSize = size;
        }
    }

    void LateUpdate()
    {
        if (minimumCourseWidth <= 0f && player != null)
            transform.position = player.transform.position + offset;
    }
}
