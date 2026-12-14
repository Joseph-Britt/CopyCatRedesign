using System;
using TMPro;
using UnityEngine;

public class MovingObstacle : MonoBehaviour {


    public float speed = 1f;
    public TextMeshProUGUI scoreText;


    private void Update() {
        transform.position += speed * Time.deltaTime * Vector3.left;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log("Collision");
        if (collision.gameObject.TryGetComponent(out Player player)) {
            player.Damage();
            Destroy(gameObject);
        } else {
            Debug.Log(scoreText);
            if (scoreText != null && int.TryParse(scoreText.text, out int score)) {
                scoreText.text = "" + (score + 1);
            }
            Destroy(gameObject);
        }
    }

}
