using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KModkit;
using System.Linq;
using System;

public class ChaosSignalScript : MonoBehaviour {
	public KMAudio Audio;
	public KMBombInfo bomb;
	public KMBombModule module;
	public KMColorblindMode ColorblindMode;
	// Use this for initialization

	public KMSelectable[] buttons;
	public GameObject[] progression;
	public GameObject status;
	public Sprite[] demons;
	public TextMesh Signal;
	public TextMesh ColorBlind;
	public AudioClip[] sounds = new AudioClip[1];

	private string[] good = {"high", "great"};
	private string[] ngood = {"low", "bad"};
	private string[] neutral = {"next", "wait"};

	private string[] morse = {".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--.."};
	private string[] tap = {"10100", "101100", "1011100", "10111100", "101111100", "110100", "1101100", "11011100", "110111100", "1101111100", "1111110100", "1110100", "11101100", "111011100", "1110111100", "11101111100", "11110100", "111101100", "1111011100", "11110111100", "111101111100", "111110100", "1111101100", "11111011100", "111110111100", "1111101111100"};
	private string[] binary = {"00001", "00010", "00011", "00100", "00101", "00110", "00111", "01000", "01001", "01010", "01011", "01100", "01101", "01110", "01111", "10000", "10001", "10010", "10011", "10100", "10101", "10110", "10111", "11000", "11001", "11010"};
	private string[] ternary = {"001", "002", "010", "011", "012", "020", "021", "022", "100", "101", "102", "110", "111", "112", "120", "121", "122", "200", "201", "202", "210", "211", "212", "220", "221", "222"};
	private string alphabet = "aABCDEFGHIJKLMNOPQRSTUVWXYZ";
	string[] toDisplay = {"", "", "", ""};

	private int[] demonIndices = {5, 7, 8, 0, 1, 4, 7, 4, 0, 3, 5, 2, 11, 10, 7, 8, 2, 11, 1, 3, 6, 9, 6, 8, 9, 10};
	private int[] solution = new int[3];
	private int stage = 0;

	static int moduleIdCounter = 1;
    int moduleID;
    private bool moduleSolved = false;
	bool initialized = false;
	int[] message = new int[5];
	int[,] displayed = {{0, 0, 0, 0, 0}, {0, 0, 0, 0, 0}, {0, 0, 0, 0, 0}, {0, 0, 0, 0, 0}};
	private bool colorblindModeEnabled;
	void Start () {
		Debug.LogFormat("[The Chaos Signal #{0}] Commencing: Version 1:0:0",moduleID);
		if(initialized == true){
			return;
		}
		moduleID = moduleIdCounter++;
		foreach(KMSelectable button in buttons){
			KMSelectable pressedButton = button;
			button.OnInteract += delegate () { ButtonPress(pressedButton); return false;};
		}
		
		colorblindModeEnabled = ColorblindMode.ColorblindModeActive;
		message[0] = UnityEngine.Random.Range(1, 26); //Can't be 26, because the consecutive letters don't wrap around. 
		message[1] = message[0] + 1;
		bool generated;
		for(int i = 2; i < 5; i++){
			generated = false;
			while(!generated){
				int candidate = UnityEngine.Random.Range(1, 27);
				if(!(message.Contains(candidate)) && candidate != message[i-1] +1 && !(i == 4 && message[0] == candidate + 1)){
					message[i] = candidate;
					generated = true;
				}
			}
		}
		Debug.LogFormat("[The Chaos Signal #{0}] The true message is {1}{2}{3}{4}{5} ",moduleID, alphabet[message[0]], alphabet[message[1]], alphabet[message[2]], alphabet[message[3]], alphabet[message[4]]);
		List<int> used = new List<int>();
		used.Add(message[0]);
		used.Add(message[1]);
		used.Add(message[2]);
		used.Add(message[3]);
		used.Add(message[4]);

		int[,] permutations = {{0, 1}, {0, 2}, {0, 3}, {1, 2}, {1, 3}, {2, 3}};
		for (int i = 0; i < 5; i++){
			int candidate = 0;
			int multi = UnityEngine.Random.Range(0, 3);
			if(multi != 2){
				int notUsed = UnityEngine.Random.Range(0, 4);
				for(int j = 0; j < 4; j++){
					if (notUsed == j){
						generated = false;
						while(!generated){
							candidate = UnityEngine.Random.Range(1, 27);
							if(!used.Contains(candidate)){
								generated = true;
							}
						}
						used.Add(candidate);
						displayed[j, i] = candidate;
					} else {
						displayed[j, i] = message[i];
					}
				}
			} else {
				int permutation = UnityEngine.Random.Range(0, 6);
				int[] notUsed = {permutations[permutation,0], permutations[permutation,1]};
				for(int j = 0; j < 4; j++){
					if (notUsed.Contains(j)){
						generated = false;
						while(!generated){
							candidate = UnityEngine.Random.Range(1, 27);
							if(!used.Contains(candidate)){
								generated = true;
							}
						}
						used.Add(candidate);
						displayed[j, i] = candidate;
					} else {
						displayed[j, i] = message[i];
					}
				}
			}
		}

		Debug.LogFormat("[The Chaos Signal #{0}] The message displayed by Morse Code is {1}{2}{3}{4}{5} ", moduleID, alphabet[displayed[0, 0]], alphabet[displayed[0, 1]], alphabet[displayed[0, 2]], alphabet[displayed[0, 3]], alphabet[displayed[0, 4]]);
		Debug.LogFormat("[The Chaos Signal #{0}] The message displayed by Tap Code is {1}{2}{3}{4}{5} ", moduleID, alphabet[displayed[1, 0]], alphabet[displayed[1, 1]], alphabet[displayed[1, 2]], alphabet[displayed[1, 3]], alphabet[displayed[1, 4]]);
		Debug.LogFormat("[The Chaos Signal #{0}] The message displayed by Binary is {1}{2}{3}{4}{5} ", moduleID, alphabet[displayed[2, 0]], alphabet[displayed[2, 1]], alphabet[displayed[2, 2]], alphabet[displayed[2, 3]], alphabet[displayed[2, 4]]);
		Debug.LogFormat("[The Chaos Signal #{0}] The message displayed by Ternary is {1}{2}{3}{4}{5} ", moduleID, alphabet[displayed[3, 0]], alphabet[displayed[3, 1]], alphabet[displayed[3, 2]], alphabet[displayed[3, 3]], alphabet[displayed[3, 4]]);
		/*Debug.Log(displayed[0, 0] + " " + displayed[0, 1] + " " + displayed[0, 2] + " " + displayed[0, 3] + " " + displayed[0, 4]);
		Debug.Log(displayed[1, 0] + " " + displayed[1, 1] + " " + displayed[1, 2] + " " + displayed[1, 3] + " " + displayed[1, 4]);
		Debug.Log(displayed[2, 0] + " " + displayed[2, 1] + " " + displayed[2, 2] + " " + displayed[2, 3] + " " + displayed[2, 4]);
		Debug.Log(displayed[3, 0] + " " + displayed[3, 1] + " " + displayed[3, 2] + " " + displayed[3, 3] + " " + displayed[3, 4]);*/
		toDisplay[0] = morse[displayed[0, 0] - 1] + " " + morse[displayed[0, 1] - 1] + " " + morse[displayed[0, 2] - 1] + " " + morse[displayed[0, 3] - 1] + " " + morse[displayed[0, 4] - 1] + " ";
		toDisplay[1] = tap[displayed[1, 0] - 1] + tap[displayed[1, 1] - 1] + tap[displayed[1, 2] - 1] + tap[displayed[1, 3] - 1] + tap[displayed[1, 4] - 1];
		toDisplay[2] = binary[displayed[2, 0] - 1] + " " + binary[displayed[2, 1] - 1] + " " + binary[displayed[2, 2] - 1] + " " + binary[displayed[2, 3] - 1] + " " + binary[displayed[2, 4] - 1] + " ";
		toDisplay[3] = ternary[displayed[3, 0] - 1] + " " + ternary[displayed[3, 1] - 1] + " " + ternary[displayed[3, 2] - 1] + " " + ternary[displayed[3, 3] - 1] + " " + ternary[displayed[3, 4] - 1] + " ";
		solution[0] = demonIndices[message[2]-1];
		solution[1] = (solution[0] + message[3])%12;
		solution[2] = (solution[1] - message[4] + 36) % 12;
		Debug.LogFormat("[The Chaos Signal #{0}] The buttons to press (given by steps clockwise from the top) are {1} {2} {3}. ", moduleID, solution[0], solution[1], solution[2]);
		initialized = true;
		StartCoroutine(chaosDisplay());
	}
	void ButtonPress(KMSelectable button){
		int pressed = Array.IndexOf(buttons, button);
		button.AddInteractionPunch();
		if(moduleSolved){
			return;
		}
		if(solution[stage] == pressed && stage != 2){
			progression[stage].GetComponent<SpriteRenderer>().sprite = demons[pressed];
			Debug.LogFormat("[The Chaos Signal #{0}] User pressed {1}. That was correct. Advancing. ", moduleID, pressed);
			StartCoroutine(FadeIn(progression[stage]));
			stage++;
			
			GetComponent<KMAudio>().PlaySoundAtTransform(sounds[0].name, transform);
		} else if(solution[stage] == pressed && stage == 2){
			progression[stage].GetComponent<SpriteRenderer>().sprite = demons[pressed];
			StartCoroutine(FadeIn(progression[stage]));
			StartCoroutine(FadeIn(status));
			Debug.LogFormat("[The Chaos Signal #{0}] User pressed {1}. That was correct. Module solved. You are now free. ", moduleID, pressed);
			stage++;
			GetComponent<KMAudio>().PlaySoundAtTransform(sounds[1].name, transform);
			GetComponent<KMBombModule>().HandlePass();
			moduleSolved = true;
		}else {
			GetComponent<KMBombModule>().HandleStrike();
			StartCoroutine(OnStrike());
			Debug.LogFormat("[The Chaos Signal #{0}] User pressed {1}. That was incorrect. Strike! ", moduleID, pressed);
		}
		
	}
	private IEnumerator FadeIn(GameObject Sprite){
		for(int i = 0; i < 84; i++){
			Sprite.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, i/83f);
			yield return new WaitForSeconds(0.01f);
		}
	}
	private IEnumerator OnStrike(){
		GetComponent<KMAudio>().PlaySoundAtTransform(sounds[2].name, transform);
		SpriteRenderer statusSprite = status.GetComponent<SpriteRenderer>();
		statusSprite.sprite = demons[13];
		statusSprite.color = new Color(1f, 1f, 1f, 1f);
		yield return new WaitForSeconds(2f);
		statusSprite.color = new Color(1f, 1f, 1f, 0f);
		statusSprite.sprite = demons[12];
		
	}
	private IEnumerator chaosDisplay(){
		yield return null;
		string Label = " ";
		int i = UnityEngine.Random.Range(0, toDisplay[2].Length);
		int j = UnityEngine.Random.Range(0, toDisplay[3].Length);
		int k = UnityEngine.Random.Range(0, toDisplay[0].Length);
		int l = UnityEngine.Random.Range(0, toDisplay[1].Length);
		while(!moduleSolved){
			if(toDisplay[2][i] == '0'){
				Signal.text = ngood[UnityEngine.Random.Range(0, ngood.Length)];
			} else if(toDisplay[2][i] == '1'){
				Signal.text = good[UnityEngine.Random.Range(0, good.Length)];
			} else {
				Signal.text = neutral[UnityEngine.Random.Range(0, neutral.Length)];
			}
			if(toDisplay[1][l] == '1'){
				Signal.text = Signal.text.ToUpper();
			}
			if(colorblindModeEnabled){
				if(toDisplay[3][j] == '0'){
					ColorBlind.text = "R";
				}else if(toDisplay[3][j] == '1'){
					ColorBlind.text = "O";
				}else if(toDisplay[3][j] == '2'){
					ColorBlind.text = "Y";
				} else {
					ColorBlind.text = "P";
				}
			}
			if(toDisplay[3][j] == '0'){
				Signal.color = new Color(1f, 0f, 0f);
			}else if(toDisplay[3][j] == '1'){
				Signal.color = new Color(1f, 0.5f, 0f);
			}else if(toDisplay[3][j] == '2'){
				Signal.color = new Color(1f, 1f, 0f);
			} else {
				Signal.color = new Color(1f, 0f, 0.5f);
			}
			if(toDisplay[0][k] == '.'){
				yield return new WaitForSeconds(0.25f);
			} else if(toDisplay[0][k] == '-'){
				yield return new WaitForSeconds(0.5f);
			} 
			i = (i+1) % toDisplay[2].Length;
			j = (j+1) % toDisplay[3].Length;
			l = (l+1) % toDisplay[1].Length;
			k = (k+1) % toDisplay[0].Length;
			Signal.color = new Color(0f, 0f, 0f, 0f);
			ColorBlind.text = " ";
			yield return new WaitForSeconds(0.3f);
			if(toDisplay[0][k] == ' '){
				yield return new WaitForSeconds(0.6f);
				k = (k+1) % toDisplay[0].Length;
			}
			
		}
		Signal.color = new Color(0.5f, 0f, 0f, 1f);
		String[] Congradulations = {"You Win", "GG", "Congrats", "Finish", "Done", "Conclusion", "Continue", "Pass"};
		Signal.text = Congradulations[UnityEngine.Random.Range(0, Congradulations.Length)];
	}
	
	IEnumerator ProcessTwitchCommand (string Command){
		yield return null;
        Command = Command.Trim().ToUpper();
		string[] Commands = Command.Split(' ');
		if (Commands.Length == 1 && (Commands[0] == "COLORBLIND" || Commands[0] == "COLOURBLIND")){
			colorblindModeEnabled = true;
			yield break;
		}
		for(int i = 0; i < Commands.Length; i++){
			if(stage == 3){
				yield break;
			}
			for(int j = 0; j < Commands[i].Length; j++){
				if(!"0123456789".Contains(Commands[i][j])){
					yield return "sendtochaterror Invalid Command. Attempted to execute a command with a non-numerical argument. Halting execution. ";
            		yield break;
				}
			}
			buttons[int.Parse(Commands[i]) % 12].OnInteract();
			yield return new WaitForSeconds(0.5f);
		}
	}
	#pragma warning disable 414
        private readonly string TwitchHelpMessage = @"Press a symbol by doing !{0} 12 2 3, where the number is the steps clockwise from the top (all numbers must be positive integers. ). Do !{0} Colorblind for colorblind support. ";
    #pragma warning restore 414

	IEnumerator TwitchHandleForcedSolve () { //Note: The way that this solver works is that it disables the restrictions to submit. 
        yield return null;
		while(stage < 3){
			buttons[solution[stage]].OnInteract();
			yield return new WaitForSeconds(0.5f);
		}
    }
	// Update is called once per frame
	void Update () {
		
	}
}
