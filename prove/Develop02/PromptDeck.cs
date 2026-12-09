using System;
using System.Collections.Generic;

class PromptDeck
{
    private readonly string[] _prompts;
    private readonly List<string> _remainingPrompts = new List<string>();

    public PromptDeck(params string[] prompts)
    {
        _prompts = prompts;
    }

    public string Next()
    {
        if (_remainingPrompts.Count == 0)
        {
            _remainingPrompts.AddRange(_prompts);
        }

        int index = Random.Shared.Next(_remainingPrompts.Count);
        string prompt = _remainingPrompts[index];
        _remainingPrompts.RemoveAt(index);
        return prompt;
    }
}