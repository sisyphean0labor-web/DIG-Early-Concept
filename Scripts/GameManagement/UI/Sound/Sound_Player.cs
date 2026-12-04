using UnityEngine;

public class Sound_Player : MonoBehaviour
{   
    public void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        
        // Создаём AudioSource на лету
        GameObject tempObj = new GameObject("TempSound");
        AudioSource audioSource = tempObj.AddComponent<AudioSource>();
        
        // Настраиваем и проигрываем
        audioSource.clip = clip;
        audioSource.pitch = Random.Range(0.8f, 1.5f);
        audioSource.Play();
        
        // Уничтожаем после проигрывания
        Destroy(tempObj, clip.length + 0.1f);
    }
    
    // Для UI кнопок (без параметров)
    public void _PlayTapSound(AudioClip tapClip)
    {
        PlaySound(tapClip);
    }
}