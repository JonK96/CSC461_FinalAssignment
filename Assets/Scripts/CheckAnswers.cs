using System.Collections;
using System.Collections.Generic;
using OVR;
using Oculus.Interaction;
using Oculus.Interaction.Collections;
using UnityEngine;

public class CheckAnswers : MonoBehaviour
{
    public Transform targetPiece;
    public bool isSolved;
    private AudioSource audioSource;
    private Rigidbody rigidbody;
    private BoxCollider boxCollider;
    private int pieceCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rigidbody = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
        pieceCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, targetPiece.position);
        if (distance < 0.05f && !isSolved)
        {
            IEnumerable<GrabInteractor> setInteractors = transform.GetChild(0).GetComponent<GrabInteractable>().Interactors;
            foreach (GrabInteractor interactor in setInteractors) { interactor.Unselect(); }
            transform.SetPositionAndRotation(targetPiece.position, targetPiece.rotation);
            targetPiece.gameObject.SetActive(false);
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            boxCollider.enabled = false;
            audioSource.Play();
            isSolved = true;
            pieceCount++;
        }
        if (pieceCount >= 4)
        {
            pieceCount = 0;
        }
    }
}
