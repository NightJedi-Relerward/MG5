using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

public class Player : MonoBehaviour
{
    private Animator _animator;

    // STEP 1 -----------------------------------------------------------------
    private NavMeshAgent _agent;
    // STEP 1 -----------------------------------------------------------------

    // STEP 4 -----------------------------------------------------------------
    private Vector3 _lastKnownLocation;
    // STEP 4 -----------------------------------------------------------------

    private Camera _mainCamera;
    private RaycastHit _raycastHit;
    private bool _raycastSuccessful = false;
    private Ray _mouseRay;

    // STEP 2 -----------------------------------------------------------------

    private void Start()
    {
        _mainCamera = Camera.main;
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _lastKnownLocation = transform.position; 
    }
    // STEP 2 -----------------------------------------------------------------

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            _mouseRay = _mainCamera.ScreenPointToRay(Input.mousePosition);
            _raycastSuccessful = Physics.Raycast(_mouseRay, out _raycastHit);

            if (_raycastSuccessful)
            {
                Vector3 mouseHitPosition = _raycastHit.point;

                // STEP 3 -----------------------------------------------------
                _agent.SetDestination(mouseHitPosition);
                // STEP 3 -----------------------------------------------------

                // STEP 5 -----------------------------------------------------
                _lastKnownLocation = transform.position;
                // STEP 5 -----------------------------------------------------
            }
        }

        // STEP 6 -------------------------------------------------------------

        if (Input.GetKeyDown(KeyCode.Space))
        {
            _agent.Warp(_lastKnownLocation);
        }
        // STEP 6 -------------------------------------------------------------）
        if (_animator != null)
        {
            _animator.SetBool("isMoving", _agent.velocity.magnitude > 0.0f);
        }
    }
    // ------------------------------------------------------------------------

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(_mouseRay);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(_raycastHit.point, 0.2f);
    }
}