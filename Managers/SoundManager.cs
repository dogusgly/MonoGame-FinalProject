using System;
using Microsoft.Xna.Framework.Audio;

namespace FinalProject.Managers
{
    public class SoundManager
    {
        private static SoundManager _instance;
        public static SoundManager Instance
        {
            get
            {
                if (_instance == null) _instance = new SoundManager();
                return _instance;
            }
        }

               private float _musicTimer = 0f;
        private int _noteIndex = 0;
        
        private readonly float[] _melody = { 261.63f, 293.66f, 329.63f, 392.00f, 329.63f, 293.66f, 392.00f, 440.00f };

        
        private DynamicSoundEffectInstance _dynamicSound;
        private const int SampleRate = 44100; 
        public SoundManager()
        {
            
            _dynamicSound = new DynamicSoundEffectInstance(SampleRate, AudioChannels.Mono);
            _dynamicSound.Play();
        }

        
        public void UpdateMusic(float deltaTime)
        {
            _musicTimer += deltaTime;
            
            if (_musicTimer >= 0.4f)
            {
                PlayTone(_melody[_noteIndex], 0.1f, 0.1f); 
                _noteIndex = (_noteIndex + 1) % _melody.Length;
                _musicTimer = 0f;
            }
        }

        
        public void PlayDamageSound()
        {
           
            PlayTone(120f, 0.15f, 0.5f);
        }

        
        public void PlayGameOverSound()
        {
            
            PlayTone(180f, 0.3f, 0.6f);
            PlayTone(130f, 0.4f, 0.6f);
        }

        
        private void PlayTone(float frequency, float duration, float volume)
        {
            int sampleCount = (int)(SampleRate * duration);
            byte[] buffer = new byte[sampleCount * 2]; 

            for (int i = 0; i < sampleCount; i++)
            {
                
                short sample = (short)(Math.Sin(2 * Math.PI * frequency * i / SampleRate) * short.MaxValue * volume);
                
                
                buffer[i * 2] = (byte)(sample & 0xFF);
                buffer[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
            }

            
            _dynamicSound.SubmitBuffer(buffer);
        }
    }
}