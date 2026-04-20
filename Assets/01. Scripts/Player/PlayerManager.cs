using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Scripting.APIUpdating;


[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerManager : MonoBehaviour
{
    private Animator _anim;
    private CharacterController _controller;
    private AudioSource _audioSource;

    private Vector3 _moveDir;

    public float moveSpeed;
    public float rotationSpeed;

    private Enums.States _currentState;
    public Enums.States CurrentState
    {
        get => _currentState;
        set
        {
            if (_currentState == value)
                return;

            _currentState = value;
            OnChangeState(_currentState);
        }
    }

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _controller = GetComponent<CharacterController>();
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        PlayerMovement();
    }

    private void PlayerMovement()
    {
        var inputDir = Vector3.right * GameManager.Instance.InputDir.x;
        inputDir += Vector3.forward * GameManager.Instance.InputDir.y;

        // 입력값이 없으면 움직임, 회전 멈춤
        if (inputDir != Vector3.zero)
        {
            _moveDir = Quaternion.Euler(0, 45f, 0) * inputDir;
            _moveDir.Normalize();
            _moveDir.y = 0;

            _controller.Move(_moveDir * moveSpeed * Time.deltaTime);

            Quaternion newRotation = Quaternion.LookRotation(_moveDir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, newRotation, rotationSpeed * Time.deltaTime);

            CurrentState = Enums.States.Move;
        }
        else
        {
            CurrentState = Enums.States.Idle; // setter안에 로직 실행을 위해 프로퍼티 정의
        }

        // 캐릭터 y 고정
        var pos = transform.position;
        pos.y = 0;
        transform.position = pos;
    }

    private void OnChangeState(Enums.States state)
    {
        switch (state)
        {
            case Enums.States.Idle:
                _anim.CrossFade(AnimHash.IDLE, 0.1f);
                break;
            case Enums.States.Move:
                _anim.CrossFade(AnimHash.MOVE, 0.05f);
                break;
            default:
                break;
        }
    }

}
