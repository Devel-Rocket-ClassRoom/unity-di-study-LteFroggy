public class HighScoreStore {
	public int HighScore { get; private set; }

	public void Renew(int score) {
		if (score > HighScore) {
			HighScore = score;
		}
	}
}