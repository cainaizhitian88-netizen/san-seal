using System;
using UnityEngine;

// MainScene の「右へ1マス」ボタンが呼び出すコンポーネント。
public sealed class HamsterMover : MonoBehaviour
{
    private Action moveRight;

    public void Bind(Action onMoveRight) => moveRight = onMoveRight;

    public void MoveRight() => moveRight?.Invoke();
}

