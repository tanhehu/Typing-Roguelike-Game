using System;
using System.Collections;
using UnityEngine;

public class LootBoxController : MonoBehaviour, IWordHolder, IDropPowerup
{
    [SerializeField] private Animator animator;
    [SerializeField] private DropPowerup dropPowerup;
    public WordController word { get; set; }
    public Vector3 wordOffset { get; set; } = new Vector3(0, 1, 0);
    public Action destroy { get; set; }
    public Action<DropChance> dropTrigger { get; set; }

    private void OnEnable()
    {
        destroy += Destroy;
        dropPowerup.holder = this;
    }

    private void OnDisable()
    {
        destroy -= Destroy;
    }

    private void Start()
    {
        SpawnWord();
    }

    #region Interfaces

    public void OnHit(float damage = 0)
    {
        animator.SetTrigger("Open");
        destroy?.Invoke();
    }

    public GameObject GameObject() { return this.gameObject; }

    #endregion

    private void Destroy()
    {
        StartCoroutine(OnDestroyCoroutine());
    }

    private IEnumerator OnDestroyCoroutine()
    {
        yield return new WaitForSeconds(1);
        dropTrigger?.Invoke(DropChance.LootBox);
        gameObject.SetActive(false);
    }


    public void SpawnWord()
    {
        word = CreateController.Instance.Create<WordController>(WordList.Instance.wordPrb);
        word.transform.SetParent(WordList.Instance.wordCanvas.transform, false);                 // Set word to a separate canvas (word canvas) so the word can appear on game screen
        word.text.text = WordList.Instance.RandomizeWord(this);                                 // Choose a word from the word pool using its index   
        word.holder = this;
    }
}
