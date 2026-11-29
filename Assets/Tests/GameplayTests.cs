using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class GameplayTests
{

    [UnitySetUp]
    public IEnumerator LoadScene()
    {
        SceneManager.LoadScene("MiniGame");
        yield return null;
        yield return new WaitForSeconds(0.5f); // bola mendarat
    }

    [UnityTest]
    public IEnumerator Jump_LiftsBall_OnlyWhenGrounded()
    {
        var player = GameObject.Find("Player");
        float startY = player.transform.position.y;
        var pc = player.GetComponent<PlayerController>();
        pc.RequestJump();
        yield return new WaitForSeconds(0.25f);
        float y1 = player.transform.position.y;
        Assert.Greater(y1, startY + 0.5f, "Bola harus naik setelah Space");

        // Tekan lagi di udara: tidak boleh double jump
        float vyBefore = player.GetComponent<Rigidbody>().linearVelocity.y;
        pc.RequestJump();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        float vyAfter = player.GetComponent<Rigidbody>().linearVelocity.y;
        Assert.Less(vyAfter, vyBefore + 1f, "Tidak boleh lompat di udara");
    }

    [UnityTest]
    public IEnumerator JumpAction_BoundToSpace()
    {
        var pi = GameObject.Find("Player").GetComponent<PlayerInput>();
        Assert.AreEqual(PlayerNotifications.SendMessages, pi.notificationBehavior);
        var jump = pi.actions.FindAction("Player/Jump", true);
        Assert.IsTrue(System.Array.Exists(jump.bindings.ToArray(), b => b.path == "<Keyboard>/space"));
        Assert.IsNotNull(pi.actions.FindAction("Player/Move", true));
        yield break;
    }

    [UnityTest]
    public IEnumerator Obstacles_SpinAndMove()
    {
        var spinner = GameObject.Find("Spinner Left").transform;
        var block = GameObject.Find("Moving Block North").transform;
        Quaternion r0 = spinner.rotation;
        Vector3 p0 = block.position;
        yield return new WaitForSeconds(0.5f);
        Assert.Greater(Quaternion.Angle(r0, spinner.rotation), 10f, "Spinner harus berputar");
        Assert.Greater(Vector3.Distance(p0, block.position), 0.5f, "Balok harus bergerak");
    }

    [UnityTest]
    public IEnumerator TimeRunsOut_ShowsGameOver()
    {
        var gm = GameManager.Instance;
        typeof(GameManager).GetField("timeLeft", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(gm, 0.3f);
        yield return new WaitForSeconds(0.6f);
        Assert.IsFalse(gm.IsPlaying);
        Assert.IsTrue(gm.loseTextObject.activeSelf);
        Assert.IsFalse(gm.winTextObject.activeSelf);
    }

    [UnityTest]
    public IEnumerator CollectAll_ShowsWin_AndPickUpAddsTime()
    {
        var gm = GameManager.Instance;
        var field = typeof(GameManager).GetField("timeLeft", BindingFlags.NonPublic | BindingFlags.Instance);
        var rb = GameObject.Find("Player").GetComponent<Rigidbody>();
        var pickups = GameObject.FindGameObjectsWithTag("PickUp");
        Assert.AreEqual(12, pickups.Length);
        int i = 0;
        foreach (var p in pickups)
        {
            float before = (float)field.GetValue(gm);
            rb.position = p.transform.position;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(p.activeSelf, "Pick up harus hilang: " + p.name);
            if (++i < pickups.Length) Assert.Greater((float)field.GetValue(gm), before + 1.5f, "Bonus waktu");
        }
        Assert.IsTrue(gm.winTextObject.activeSelf);
        Assert.IsFalse(gm.IsPlaying);
    }

    [UnityTest]
    public IEnumerator FloatingPickUp_NotReachableWithoutJump()
    {
        var rb = GameObject.Find("Player").GetComponent<Rigidbody>();
        var high = GameObject.Find("PickUp (Jump) 1");
        var pos = high.transform.position;
        rb.position = new Vector3(pos.x, 0.5f, pos.z);
        yield return new WaitForSeconds(0.3f);
        Assert.IsTrue(high.activeSelf, "Pick up melayang tidak boleh terambil tanpa lompat");
    }
}
