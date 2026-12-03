using System.Collections;
using TMPro;
using UnityEngine;

public class TextBoxMovement : MonoBehaviour
{
    [SerializeField]
    public string inputText;

    [SerializeField]
    private int _walkSpeed = 10;

    [SerializeField]
    private int _rotateSpeed = 50;

    [SerializeField]
    private Rigidbody _rb;

    bool forward;
    bool backward;
    bool left;
    bool right;
    bool ground;

    bool isMoving;


    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        forward = false;
        backward = false;
        left = false;
        right = false;
        ground = true;
        isMoving = false;
    }

    private void FixedUpdate()
    {
        if (isMoving) return;

        switch (inputText)
        {
            case "walk":
            case "forward":
            case "walk forward":
            case "go":
            case "go forward":
            case "go straight":
            case "march":
            case "strut":
                Debug.Log("WalkForward");
                Walk();
                break;

            case "move left":
            case "strafe left":
                Debug.Log("WalkLeft");
                StrafeLeft();
                break;

            case "move right":
            case "strafe right":
                Debug.Log("Walkright");
                StrafeRight();
                break;

          

            case "backwards":
            case "backward":
            case "reverse":
            case "walk back":
            case "walk backwards":
            case "walk backward":
            case "backpedal":
            case "retreat":
            case "move back":
            case "move backwards":
            case "move backward":
            case "back":
                Debug.Log("Backwards");

                WalkBack();
                break;

            

            case "turn left":
            case "look left":
            case "swivel left":
                Debug.Log("TurnLeft");
                TurnLeft();
                break;

            case "turn right":
            case "look right":
            case "swivel right":
                Debug.Log("TurnRight");
                TurnRight();
                break;

            



        }
    }

    private void Walk()
    {
        inputText = "";
        //Sets a target location to go to
        Vector3 targetPosition = _rb.position + (transform.forward * 10f);
        isMoving = true;
        StartCoroutine(SmoothMovement(targetPosition));
    }

    private void WalkBack()
    {
        inputText = "";
        //Sets a target location to go to
        Vector3 targetPosition = _rb.position + (transform.forward * -10f);
        isMoving = true;
        StartCoroutine(SmoothMovement(targetPosition));
    }
    private void StrafeLeft()
    {
        inputText = "";
        //Sets a target location to go to
        Vector3 targetPosition = _rb.position + (transform.right * -10f);
        isMoving = true;
        StartCoroutine(SmoothMovement(targetPosition));
    }

    private void StrafeRight()
    {
        inputText = "";
        //Sets a target location to go to
        Vector3 targetPosition = _rb.position + (transform.right * 10f);
        isMoving = true;
        StartCoroutine(SmoothMovement(targetPosition));
    }

    private void TurnLeft()
    {
        inputText = "";
        Quaternion targetRotation = _rb.rotation * Quaternion.Euler(0f, -90f, 0f);
        isMoving = true;
        StartCoroutine(SmoothRotation(targetRotation));
    }

    private void TurnRight()
    {
        inputText = "";
        Quaternion targetRotation = _rb.rotation * Quaternion.Euler(0f, 90f, 0f);
        isMoving = true;
        StartCoroutine(SmoothRotation(targetRotation));
    }

    private IEnumerator SmoothMovement(Vector3 targetPosition)
    {

       while (_rb.position != targetPosition)
        {
            _rb.position = Vector3.MoveTowards(_rb.position, targetPosition, _walkSpeed * Time.fixedDeltaTime);
            targetPosition.y = _rb.position.y;
            if (Vector3.Distance(_rb.position, targetPosition) < 0.1f)
            {
                _rb.position = targetPosition;
                isMoving = false;
                yield break;
            }
            yield return new WaitForFixedUpdate();
        }
    }


    private IEnumerator SmoothRotation(Quaternion targetRotation)
    {
        while (Quaternion.Angle(_rb.rotation, targetRotation) > 0.1f)
        {
            _rb.MoveRotation(Quaternion.RotateTowards(_rb.rotation, targetRotation, _rotateSpeed * Time.fixedDeltaTime));
            yield return new WaitForFixedUpdate();
        }
        _rb.MoveRotation(targetRotation);
        isMoving = false;
        yield break;
    }
}
