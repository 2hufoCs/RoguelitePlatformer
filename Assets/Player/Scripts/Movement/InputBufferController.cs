using System;
using System.Collections.Generic;
using UnityEngine;

public class InputBufferController
{
    private static List<InputBuffer> _bufferList = new();
    private const float BufferTimer = .1f;
    
    public static List<ModuleKeybindData> BufferModuleList
    {
        get
        {
            List<ModuleKeybindData> data = new();
            foreach (InputBuffer buffer in _bufferList)
                data.Add(buffer.Data);
            return data;
        }
    }
    public static List<InputBuffer> BufferList => _bufferList;

    public static void Enqueue(ModuleKeybindData data)
    {
        foreach (InputBuffer buffer in _bufferList)
        {
            if (buffer.Data == data)
            {
                buffer.Timer = BufferTimer;
                return;
            }
        }
        _bufferList.Add(new InputBuffer(data, data.AddBufferTime ? BufferTimer : .0001f));
    }

    public static ModuleKeybindData Dequeue()
    {
        ModuleKeybindData data = _bufferList[0].Data;
        _bufferList.RemoveAt(0);
        return data;
    }

    public static void Remove(ModuleKeybindData data)
    {
        for (int i = 0; i < _bufferList.Count; i++)
        {
            if (_bufferList[i].Data == data)
            {
                _bufferList.RemoveAt(i);
                break;
            }
        }
    }
    
    public static ModuleKeybindData Peek() => _bufferList[0].Data;
}

public class InputBuffer
{
    private ModuleKeybindData _data;
    private float _timer;
    
    public ModuleKeybindData Data => _data;

    public float Timer
    {
        get { return _timer; }
        set
        {
            _timer = value;
            if (_timer <= 0) InputBufferController.Remove(_data);
        }
    }
    
    public InputBuffer(ModuleKeybindData data, float timer)
    {
        _data = data;
        _timer = timer;
    }
}