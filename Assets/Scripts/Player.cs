using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    [SerializeField] private Inputs _inputs;
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _mouseSens;

    private Rigidbody _rb;
    private Camera _camera;

    private float _xRotation = 0;
    private float _yRotation = 0;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _camera = Camera.main;

        _inputs.shootEvent.AddListener(OnShoot);
        _inputs.jumpEvent.AddListener(OnJump);
    }


    private void Update()
    {
        OnMove();
        OnLook();
    }

    private void OnMove()
    {
        _rb.AddRelativeForce(new Vector3(_inputs.move.x, 0, _inputs.move.y) * _speed * Time.deltaTime);
    }

    private void OnLook()
    {
        _xRotation -= _inputs.look.y;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        _yRotation += _inputs.look.x;

        _camera.transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
        transform.rotation = Quaternion.Euler(0, _yRotation, 0);
    }

    private void OnJump()
    {
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    private void OnShoot()
    {
        print("ïèó ïèó ïèó");
    }
}