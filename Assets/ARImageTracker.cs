using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
public class ARImageTracker : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager imageManager;
    [SerializeField] private GameObject contentPrefab;
    private void OnEnable()
    {
        imageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
    }
    private void OnDisable()
    {
        imageManager.trackablesChanged.RemoveListener(OnTrackedImagesChange
       d);
    }
    private void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTracke
   dImage> eventArgs)
    {
        //Added Trackables
        foreach (var trackedImage in eventArgs.added)
        {
            GameObject spawnedContent = Instantiate(
            contentPrefab,
            trackedImage.transform.position,
            trackedImage.transform.rotation
            );
            spawnedContent.transform.SetParent(trackedImage.transform);
        }
        //Updated Trackables
        foreach (var trackedImage in eventArgs.updated)
        {
            if (trackedImage.transform.childCount > 0)
            {
                GameObject content = trackedImage.transform.GetChild(0).gameO
           bject;
                bool isTracking = trackedImage.trackingState == TrackingStat
           e.Tracking;
                content.SetActive(isTracking);
            }
        }
        //Removed Trackables
        foreach (var pair in eventArgs.removed)
        {
            // 'removed' is a dictionary: Key is the TrackableId, Value is th

       e ARTrackedImage
        ARTrackedImage removedImage = pair.Value;
            Debug.Log("Image removed: " + removedImage.referenceImage.name);
        }
    }
}