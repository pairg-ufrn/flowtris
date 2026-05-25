using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public class LogFilesCleaner : MonoBehaviour
{
    [SerializeField] bool canItCleanLogFiles;
    // Start is called before the first frame update
    void Start()
    {
        if(canItCleanLogFiles)
        {
            StartCoroutine(DeleteLogFiles());
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator DeleteLogFiles()
    {
        string logFilesFolderPath = Application.persistentDataPath;
         if(Directory.Exists(logFilesFolderPath))
            {
                try{
                    
                    // Get all files in the folder with the .csv extension
                    string[] csvFiles = Directory.GetFiles(logFilesFolderPath, "*.csv");
                    foreach (string csvLogFile in csvFiles)
                    {
                        

                        // Delete the file
                        File.Delete(csvLogFile);
                        Debug.Log($"Deleted file: {csvLogFile}");
                        // Yield for one frame to avoid freezing the game during deletion
                    }    
                    Debug.Log("CSV temporary file deleted");
                    
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error deleting file: {ex.Message}");
                }
                // Yield for one frame after the deletion loop to avoid freezing the game
                yield return null;
                
            }
            else
            {
                Debug.Log("folder which I'm trying to delete does not exist");
            }
    }
}
