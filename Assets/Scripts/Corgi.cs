using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Corgi : MonoBehaviour
{
    public Sprite NormalSprite;
    public Sprite DrunkSprite;
    public UI Ui;
    public Game Game;
    public Sounds Sounds;
    public ParticleSystem BubbleParticles;
    
    private SpriteRenderer corgiSpriteRenderer;
    private bool isDrunk  = false;
    private bool isPlastered  = false;
    private Coroutine soberUpCoroutine;

    private int randomMoveCounter = 0;
    private int lastRandomDirection = 0;

    public void Awake()
    {
        corgiSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Update()
    {
        if (isPlastered)
        {
            MoveRandomly();
        }
    }

    public void Reset()
    {
        isPlastered = false;
        isDrunk = false;
        ChangeToNormalSprite();
        corgiSpriteRenderer.flipX = false;
        transform.position = new Vector3(0, 0, 0);
    }

    private void MoveRandomly()
    {
        int direction = lastRandomDirection;
        
        if (randomMoveCounter == 0)
        {
            direction = Random.Range(0, 4);
            randomMoveCounter = Random.Range(GameParameters.CorgiMinimumRandomMoveLength,
                GameParameters.CorgiMaximumRandomMoveLength);
            lastRandomDirection = direction;
        }

        switch (direction)
        {
            case 0:
                Move(Vector2.up);
                break;
            case 1:
                Move(Vector2.down);
                break;
            case 2:
                Move(Vector2.left);
                break;
            case 3:
                Move(Vector2.right);
                break;
        }
        
        randomMoveCounter--;
    }

    public void MoveManually(Vector2 direction)
    {
        if (!Game.IsPlaying())
            return;
        
        if (isPlastered)
            return;
        Move(direction);
    }

    public void Move(Vector2 direction)
    {
        direction = ApplyDrunkeness(direction);
        FaceCorrectDirection(direction);
        
        Vector2 movement = direction * GameParameters.CorgiMoveSpeed * Time.deltaTime;
        corgiSpriteRenderer.transform.Translate(movement);

        corgiSpriteRenderer.transform.position = SpriteTools.ConstrainToScreen(corgiSpriteRenderer);
    }

    private Vector2 ApplyDrunkeness(Vector2 direction)
    {
        if (!isDrunk)
            return direction;

        direction.x = direction.x * -1;
        direction.y = direction.y * -1;

        return direction;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Beer")
        {
            GetDrunk();
            Sounds.PlayBeerSound();
            Destroy(other.gameObject);
        }
        if (other.tag == "Bone")
        {
            AddPointToScore();
            Sounds.PlayBoneSound();
            Destroy(other.gameObject);
        }
        if (other.tag == "Pill")
        {
            SoberUp();
            Sounds.PlayPillSound();
            Destroy(other.gameObject);
        }

    }

    private void AddPointToScore()
    {
        ScoreKeeper.AddPoint();
        Ui.ShowScore();

    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.tag == "Moonshine")
        {
            GetPlastered();
            Sounds.PlayMoonshineSound();
            Destroy(other.gameObject);
        }
    }

    private void GetPlastered()
    {
        isPlastered = true;
        Inebriate();
    }

    private void GetDrunk()
    {
        isDrunk = true;
        Inebriate();
    }
    
    private void Inebriate()
    {
        ChangeToDrunkSprite();
        StartSoberingUp();
        BubbleParticles.Play();
    }

    private void StartSoberingUp()
    {
        if (soberUpCoroutine != null)
        {
            StopCoroutine(soberUpCoroutine);
        }
        soberUpCoroutine = StartCoroutine(CountdownUntilSober());
    }

    private IEnumerator CountdownUntilSober()
    {
        yield return new WaitForSeconds(GameParameters.CorgiDrunkSeconds);
        SoberUp();
    }

    private void SoberUp()
    {
        isDrunk = false;
        isPlastered = false;
        ChangeToNormalSprite();
        BubbleParticles.Stop();
    }

    private void ChangeToNormalSprite()
    {
        corgiSpriteRenderer.sprite = NormalSprite;
    }

    private void ChangeToDrunkSprite()
    {
        corgiSpriteRenderer.sprite = DrunkSprite;
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    private void FaceCorrectDirection(Vector2 direction)
    {
        // if we're facing right 
        if (direction.x > 0)
        {
            corgiSpriteRenderer.flipX = false;
        }
        else if (direction.x < 0)
        {
            corgiSpriteRenderer.flipX = true;
        }
    }
}
