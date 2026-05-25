using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using System;
using JetBrains.Annotations;
using Lean.Localization;
using Org.BouncyCastle.Bcpg;
using System.Reflection;

public class LabelBigSurveyProgressReport : MonoBehaviour
{
    private bool isTheSurveyAboutFlowState;// a boolean telling if the survey being asked is about state or dispositional flow;// 

    private string[] surveyInstructions = new string[] { "Please answer the questions thinking about the game you just played. There is no right or wrong answer. Think about how you felt while playing, and answer the questions using the rating. For each question, mark the number that corresponds to your experience.", "Please answer the following questions in relation to your experience in the event or activity you have just completed. These questions relate to the thoughts and feelings you may have experienced while taking part. There are no right or wrong answers. Think about how you felt during the event/activity, then answer the questions using the rating scale below. For each question, mark the number that best matches your experience.", "Please answer the questions by thinking about playing a game you really enjoy. Reflect on the feelings and thoughts you have while playing the game you love. You may experience these characteristics some of the time, all the time, or not at all. There is no right or wrong answer. Think about how often you experience each situation described during your gaming, and answer the questions using the rating. For each question, mark the number that corresponds to your experiences.", "Please answer the following questions in relation to your experience in your chosen activity. These questions relate to the thoughts and feelings you may experience during participation in your activity. You may experience these characteristics some of the time, all of the time, or none of the time. There are no right or wrong answers. Think about how often you experience each characteristic during your activity, then mark the number that best matches your experience." };// ORDER OR INSTRUCTIONS: 0 = GOES, 1 = FSS-2, 2 = D-GOES, 3 = DFS-2
    private string[] surveyInstructionsPortuguese = new string[] { "Por favor responda as questões pensando na jogatina que acabou de completar. Não há resposta certa ou errada. Pense em como você se sentiu jogando, e resposta as questões usando a classificação. Para cada questão, marque o número que corresponde à sua experiência.", "Por favor, responda às seguintes perguntas em relação à sua experiência no evento ou atividade que você acabou de concluir. Essas perguntas se relacionam aos pensamentos e sentimentos que você pode ter experimentado ao participar. Não há respostas certas ou erradas. Pense em como você se sentiu durante o evento/atividade e, em seguida, responda às perguntas usando a escala de classificação abaixo. Para cada pergunta, marque o número que melhor corresponde à sua experiência.", "Por favor responda as questões pensando na jogatina de um jogo que gosta bastante de jogar. Reflita sobre os sentimentos e pensamentos que você tem enquanto joga o jogo que ama. Você pode presenciar essas características algumas vezes, o tempo todo, ou nenhuma vez. Não há resposta certa ou errada. Pense no quão frequente você presencia cada situação descrita durante suas jogatinas, e responda as questões usando a classificação. Para cada questão, marque o número que corresponde às suas experiências.", "Por favor, responda às seguintes perguntas em relação à sua experiência na atividade escolhida. Essas perguntas se relacionam aos pensamentos e sentimentos que você pode experimentar durante a participação em sua atividade. Você pode experimentar essas características algumas vezes, o tempo todo ou nenhuma vez. Não há respostas certas ou erradas. Pense em quantas vezes você experimenta cada característica durante sua atividade e, em seguida, marque o número que melhor corresponde à sua experiência." };
    
    private string[] surveyQuestionsLong = new string[] { "1. I had the skill needed to overcome the game challenges.", "2. The game was winnable.", "3. I felt the game was challenging, not a burden.", "4. The game remained challenging.", "5. I clearly knew what I had to do in the game.", "6. I felt like I was able to achieve the game objectives.", "7. The game goals were doable for the time I had to play.", "8. I felt like I could win the game, with practice.", "9. The game taught me how to play.", "10. It was easy to learn how to play the game.", "11. The game let me think of my own strategies.", "12. I understood how the game works.", "13. I was able to play the game without feeling too much effort.", "14. The way to play was easy and light.", "15. I felt at ease with the amount of things to do in the game.", "16. Overall, I felt that the game flowed well.", "17. I stayed focused on completing the game challenges.", "18. Sound elements helped me feel focused on the game.", "19. The rules on which the game works helped me feel focused in the game.", "20. I was able to avoid distractions while playing.", "21. I could develop my own game strategies.", "22. My choices contributed to the direction of the game.", "23. I felt in control of the game situation.", "24. I lost track of myself while playing.", "25. I felt like no one judged me when I played.", "26. Nothing was going through my head, just the game.", "27. I was fine with ignoring the time spent playing the game.", "28. I was able to avoid feeling pressured for time during the game.", "29. Time passed without me even noticing.", "30. The game remained fun while playing.", "31. I feel like my gaming experience was unique.", "32. I felt like playing this game again.", "33. Win or lose, I had a good time." };
    private string[] surveyQuestionsShort = new string[] { "1. I had the skill needed to overcome the game challenges.", "2. I felt like I was able to achieve the game objectives.", "3. I understood how the game works.", "4. I was able to play the game without feeling too much effort.", "5. I felt at ease with the amount of things to do in the game.", "6. I stayed focused on completing the game challenges.", "7. I felt in control of the game situation.", "8. I could develop my own game strategies.", "9. Time passed without me even noticing.", "10. I was fine with ignoring the time spent playing the game.", "11. Nothing was going through my head, just the game.", "12. I feel like playing this game again.", "13. Win or lose, I had a good time." };
    private string[] surveyFSS2QuestionsLong = new string[] { "1. I was challenged, but I believed my skills would allow me to meet the challenge.", "2. I did things correctly without thinking about trying to do so.", "3. I knew clearly what I wanted to do.", "4. It was really clear to me how I was going.", "5. My attention was focused entirely on what I was doing.", "6. I had a sense of control over what I was doing.", "7. I was not concerned with what others may have been thinking of me.", "8. Time seemed to alter (either slowed down or speeded up).", "9. I really enjoyed the experience of what I was doing.", "10. My abilities matched the challenge of what I was doing.", "11. Things just seemed to be happening automatically.", "12. I had a strong sense of what I wanted to do.", "13. I was aware of how well I was doing.", "14. It was no effort to keep my mind on what was happening.", "15. I felt like I could control what I was doing.", "16. I was not concerned with how others may have been evaluating me.", "17. The way time passed seemed to be different from normal.", "18. I loved the feeling of what I was doing, and want to capture this feeling again.", "19. I felt I was competent enough to meet the demands of the situation.", "20. I did things automatically, without thinking too much.", "21. I knew what I wanted to achieve.", "22. I had a good idea about how well I was doing while I was involved in the task/activity.", "23. I had total concentration.", "24. I had a feeling of total control over what I was doing.", "25. I was not concerned with how I was presenting myself.", "26. It felt like time went by quickly.", "27. The experience left me feeling great.", "28. The challenge and my skills were at an equally high level.", "29. I did things spontaneously and automatically without having to think.", "30. My goals were clearly defined.", "31. I could tell by the way things were progressing how well I was doing.", "32. I was completely focused on the task at hand.", "33. I felt in total control of my actions.", "34. I was not worried about what others may have been thinking of me.", "35. I lost my normal awareness of time.", "36. I found the experience extremely rewarding." };
    private string[] surveyFSS2QuestionsShort = new string[] { "1. I felt I was competent enough to meet the demands of the situation.", "2. I did things spontaneously and automatically without having to think.", "3. I had a strong sense of what I wanted to do.", "4. I had a good idea about how well I was doing while I was involved in the task/activity.", "5. I was completely focused on the task at hand.", "6. I had a feeling of total control over what I was doing.", "7. I was not worried about what others may have been thinking of me.", "8. The way time passed seemed to be different from normal.", "9. I found the experience extremely rewarding." };

    private string[] surveyQuestionsLongPortuguese = new string[] { "1. Eu tinha a habilidade necessária para vencer os desafios de jogo.", "2. O jogo estava vencível.", "3. Senti que o jogo era desafiador, e não trabalhoso.", "4. O jogo permaneceu desafiador.", "5. Eu sabia claramente o que tinha de fazer no jogo.", "6. Senti que conseguia cumprir com os objetivos de jogo.", "7. Os objetivos de jogo foram alcançáveis para o tempo que eu normalmente tenho para jogar.", "8. Senti que conseguiria vencer o jogo, com a prática.", "9. O jogo me ensinou como jogar.", "10. Foi fácil aprender a jogar o jogo.", "11. O jogo me deixou pensar nas minhas próprias estratégias.", "12. Eu entendi como o jogo funciona.", "13. Eu consegui focar no jogo sem sentir muito esforço.", "14. Foi fácil e leve a forma de jogar.", "15. Me senti tranquilo com a quantidade de coisas para fazer no jogo.", "16. No geral, senti que a jogatina fluiu bem.", "17. Eu me mantive focado em completar os desafios de jogo.", "18. Elementos sonoros ajudaram a me sentir concentrado no jogo.", "19. As regras nas quais o jogo funciona ajudaram a me sentir atento no jogo.", "20. Eu consegui evitar distrações enquanto jogava.", "21. Eu conseguia elaborar minhas próprias estratégias de jogo.", "22. Minhas escolhas contribuíram para o rumo do jogo.", "23. Eu me senti no domínio da situação de jogo.", "24. Eu perdi a noção de mim mesmo enquanto jogava.", "25. Senti que ninguém me julgava ao jogar.", "26. Nada passava pela minha cabeça, só o jogo.", "27. Fiquei tranquilo em ignorar o tempo gasto no jogo.", "28. Consegui evitar me sentir pressionado com tempo durante o jogo.", "29. O tempo passou sem eu nem perceber.", "30. O jogo permaneceu divertido enquanto jogava.", "31. Senti que minha experiência de jogo foi única.", "32. Senti vontade de voltar a jogar esse jogo novamente.", "33. Vencendo ou perdendo, eu tive um bom momento." };
    private string[] surveyQuestionsShortPortuguese = new string[] { "1. Eu tinha a habilidade necessária para vencer os desafios de jogo.", "2. Senti que conseguia cumprir com os objetivos de jogo.", "3. Eu entendi como o jogo funciona.", "4. Eu consegui focar no jogo sem sentir muito esforço.", "5. Me senti tranquilo com a quantidade de coisas para fazer no jogo.", "6. Eu me mantive focado em completar os desafios de jogo.", "7. Eu me senti no domínio da situação de jogo.", "8. Eu conseguia elaborar minhas próprias estratégias de jogo.", "9. O tempo passou sem eu nem perceber.", "10. Fiquei tranquilo em ignorar o tempo gasto no jogo.", "11. Nada passava pela minha cabeça, só o jogo.", "12. Senti vontade de voltar a jogar esse jogo novamente.", "13. Vencendo ou perdendo, eu tive um bom momento." };
    private string[] surveyFSS2QuestionsLongPortuguese = new string[] { "1. Eu me senti desafiado (a), mas acreditei que minhas habilidades me permitiriam alcançar o desafio.", "2. Eu fiz os movimentos corretos sem pensar em como faze-los.", "3. Eu sabia exatamente o que eu queria fazer.", "4. Estava muito claro para mim como estava sendo meu desempenho.", "5. Minha atenção estava totalmente focada no que eu estava fazendo.", "6. Eu tinha controle sobre o que eu estava fazendo.", "7. Eu não estava preocupado (a) com o que os outros poderiam estar pensando de mim.", "8. O tempo parecia se alterar (mais lento ou mais depressa)", "9.  Eu realmente gostei da experiencia.", "10. Minhas habilidades corresponderam ao alto desafio da situação.", "11. As coisas pareciam acontecer automaticamente.", "12. Eu tinha uma forte noção do que eu queria fazer.", "13. Eu estava consciente do quão bem eu estava me desempenhando.", "14. Não foi esforço nenhum manter meu pensamento no que estava acontecendo.", "15. Eu sentia que podia controlar o que estava fazendo.", "16. Eu não estava preocupado(a) com a forma como os outros poderiam estar me avaliando.", "17. A maneira que o tempo passava parecia ser diferente do normal.", "18. Eu amei a sensação do desempenho e quero senti-la novamente.", "19. Eu senti que eu era competente o bastante para atender as altas demandas da situação.", "20. Eu realizei os movimentos automaticamente, sem pensar muito.", "21. Eu sabia o que eu queria alcançar.", "22. Eu tinha uma boa ideia sobre o quão bem estava indo enquanto executava a atividade", "23. Eu tinha total concentração.", "24. Eu tinha um sentimento de total controle.", "25. Eu não estava preocupado(a) com a forma como eu estava me apresentando.", "26. Parecia que o tempo passava rapidamente.", "27. A experiencia me fez sentir muito bem.", "28. Os desafios e as minhas habilidades estavam em um nível igualmente alto.", "29. Eu fiz coisas de maneira espontanea e automática, sem ter que pensar.", "30. Minhas metas estavam claramente definidas.", "31. Eu poderia dizer, pelo meu desempenho, o quão bem eu estava indo.", "32. Eu estava completamente focado(a) na tarefa em questão.", "33. Eu sentia que tinha controle total do meu corpo.", "34. Eu não estava preocupado(a) com o que os outros poderiam estar pensando de mim.", "35. Eu perdi minha consciencia normal sobre o tempo.", "36. Eu achei a experiencia extremamente gratificante." };
    private string[] surveyFSS2QuestionsShortPortuguese = new string[] { "1. Eu senti que eu era competente o bastante para atender as altas demandas da situação.", "2. Eu fiz coisas de maneira espontânea e automática,sem ter que pensar.", "3. Eu tinha uma forte noção do que eu queria fazer.", "4. Eu tinha uma boa ideia sobre o quão bem estava indo enquanto executava a atividade.", "5. Eu estava completamente focado(a) na tarefa em questão.", "6. Eu tinha um sentimento de total controle.", "7. Eu não estava preocupado(a) com o que os outros poderiam estar pensando de mim.", "8. A maneira que o tempo passava parecia ser diferente do normal.", "9. Eu achei a experiência extremamente gratificante." };


    private string[] surveyQuestionsDispositionalLong = new string[] { "1. I have the skill needed to overcome the game challenges.", "2. The game is winnable.", "3. I feel the game is challenging, not a burden.", "4. The game remains challenging.", "5. I clearly know what I have to do in the game.", "6. I feel like I am able to achieve the game objectives.", "7. The game goals are doable for the time I normally have to play.", "8. I feel like I can win the game, with practice.", "9. The game teaches me how to play.", "10. It's easy to learn how to play the game.", "11. The game lets me think of my own strategies.", "12. I understand how the game works.", "13. I am able to play the game without feeling too much effort.", "14. The way to play is easy and light.", "15. I feel at ease with the amount of things to do in the game.", "16. Overall, I feel that the game flows well.", "17. I stay focused on completing the game challenges.", "18. Sound elements help me feel focused on the game.", "19. The rules on which the game works help me feel focused in the game.", "20. I am able to avoid distractions while playing.", "21. I can develop my own game strategies.", "22. My choices contribute to the direction of the game.", "23. I feel in control of the game situation.", "24. I lose track of myself while playing.", "25. I feel like no one judges me when I play.", "26. Nothing goes through my head, just the game.", "27. I am fine with ignoring the time spent playing the game.", "28. I am able to avoid feeling pressured for time during the game.", "29. Time passes without me even noticing.", "30. The game remains fun while playing.", "31. I feel like my gaming experiences are unique.", "32. I feel like playing this game again.", "33. Win or lose, I have a good time." };
    private string[] surveyQuestionsDispositionalShort = new string[] { "1. I have the skill needed to overcome the game challenges.", "2. I feel like I am able to achieve the game objectives.", "3. I understand how the game works.", "4. I am able to play the game without feeling too much effort.", "5. I feel at ease with the amount of things to do in the game.", "6. I stay focused on completing the game challenges.", "7. I feel in control of the game situation.", "8. I can develop my own game strategies.", "9. Time passes without me even noticing.", "10. I am fine with ignoring the time spent playing the game.", "11. Nothing is going through my head, just the game.", "12. I feel like playing this game again.", "13. Win or lose, I have a good time." };
    private string[] surveyDFS2QuestionsLong = new string[] { "1. I am challenged, but I believe my skills will allow me to meet the challenge.", "2. I do things correctly without thinking about trying to do so.", "3. I know clearly what I want to do.", "4. It is really clear to me how I am going.", "5. My attention is focused entirely on what I am doing.", "6. I have a sense of control over what I am doing.", "7. I am not concerned with what others may been thinking of me.", "8. Time seems to alter (either slows down or speeds up).", "9. I really enjoy the experience of what I am doing.", "10. My abilities match the challenge of what I am doing.", "11. Things just seem to happen automatically.", "12. I have a strong sense of what I want to do.", "13. I am aware of how well I am doing.", "14. It is no effort to keep my mind on what is happening.", "15. I feel like I can control what I am doing.", "16. I am not concerned with how others may be evaluating me.", "17. The way time passes seems to be different from normal.", "18. I love the feeling of what I am doing and want to capture this feeling again.", "19. I feel I am competent enough to meet the demands of the situation.", "20. I do things automatically, without thinking too much.", "21. I know what I want to achieve.", "22. I have a good idea about how well I am doing while I am involved in the task/activity.", "23. I have total concentration.", "24. I have a feeling of total control over what I am doing.", "25. I am not concerned with how I am presenting myself.", "26. It feels like time goes by quickly.", "27. The experience leaves me feeling great.", "28. The challenge and my skills are at an equally high level.", "29. I do things spontaneously and automatically without having to think.", "30. My goals are clearly defined.", "31. I can tell by the way things are progressing how well I am doing.", "32. I am completely focused on the task at hand.", "33. I feel in total control of my actions.", "34. I am not worried about what others may have been thinking of me.", "35. I lose my normal awareness of time.", "36. The experience is extremely rewarding." };
    private string[] surveyDFS2QuestionsShort = new string[] { "1. I feel I am competent enough to meet the demands of the situation.", "2. I do things spontaneously and automatically without having to think.", "3. I have a strong sense of what I want to do.", "4. I have a good idea about how well I am doing while I am involved in the task/activity.", "5. I am completely focused on the task at hand.", "6. I have a feeling of total control over what I am doing.", "7. I am not worried about what others may be thinking of me.", "8. The way time passes seems to be different from normal.", "9. The experience is extremely rewarding." };

    private string[] surveyQuestionsDispositionalLongPortuguese = new string[] { "1. Eu tenho a habilidade necessária para vencer os desafios do jogo.", "2. O jogo é vencível.", "3. Sinto que o jogo é desafiador, e não trabalhoso.", "4. O jogo permanece desafiador.", "5. Eu sei claramente o que tenho de fazer no jogo.", "6. Sinto que consigo cumprir com os objetivos do jogo.", "7. Os objetivos do jogo são alcançáveis para o tempo que eu normalmente tenho para jogar.", "8. Sinto que consigo vencer o jogo, com a prática.", "9. O jogo me ensina como jogar.", "10. É fácil aprender a jogar o jogo.", "11. O jogo me deixa pensar nas minhas próprias estratégias.", "12. Eu entendo como o jogo funciona.", "13. Eu consigo focar no jogo sem sentir muito esforço.", "14. É fácil e leve a forma de jogar.", "15. Me sinto tranquilo com a quantidade de coisas para fazer no jogo.", "16. No geral, sinto que a jogatina flui bem.", "17. Eu me mantenho focado em completar os desafios do jogo.", "18. Elementos sonoros ajudam a me sentir concentrado no jogo.", "19. As regras nas quais o jogo funciona ajudam a me sentir atento no jogo.", "20. Eu consigo evitar distrações enquanto jogava.", "21. Eu consigo elaborar minhas próprias estratégias no jogo.", "22. Minhas escolhas contribuem para o rumo do jogo.", "23. Eu me sinto no domínio da situação do jogo.", "24. Eu perco a noção de mim mesmo enquanto jogo.", "25. Sinto que ninguém me julga ao jogar.", "26. Nada passa pela minha cabeça, só o jogo.", "27. Fico tranquilo em ignorar o tempo gasto no jogo.", "28. Consigo evitar me sentir pressionado com tempo durante o jogo.", "29. O tempo passa sem eu nem perceber.", "30. O jogo permanece divertido enquanto jogo.", "31. Sinto que minhas experiências no jogo são únicas.", "32. Sinto vontade de voltar a jogar esse jogo.", "33. Vencendo ou perdendo, eu tenho um bom momento." };
    private string[] surveyQuestionsDispositionalShortPortuguese = new string[] { "1. Eu tenho a habilidade necessária para vencer os desafios do jogo.", "2. Sinto que consigo cumprir com os objetivos do jogo.", "3. Eu entendo como o jogo funciona.", "4. Eu consigo focar no jogo sem sentir muito esforço.", "5. Me sinto tranquilo com a quantidade de coisas para fazer no jogo.", "6. Eu me mantenho focado em completar os desafios do jogo.", "7. Eu me sinto no domínio da situação do jogo.", "8. Eu consigo elaborar minhas próprias estratégias do jogo.", "9. O tempo passa sem eu nem perceber.", "10. Fico tranquilo em ignorar o tempo gasto no jogo.", "11. Nada passa pela minha cabeça, só o jogo.", "12. Sinto vontade de voltar a jogar esse jogo novamente.", "13. Vencendo ou perdendo, eu tenho um bom momento." };
    private string[] surveyDFS2QuestionsLongPortuguese = new string[] { "1. Sou desafiado, mas acredito que minhas habilidades me permitirão enfrentar esse desafio.", "2. Eu faço as coisas corretamente, sem precisar pensar sobre isso.", "3. Eu sei claramente o que quero fazer.", "4. É claro para mim como estou me saindo.", "5. Minha atenção está inteiramente focada no que estou fazendo.", "6. Eu tenho um senso de controle sobre o que estou fazendo.", "7. Eu não me importo com o que os outros possam estar pensando sobre mim.", "8. O tempo parece alterar (fica mais lento ou mais acelerado).", "9. Eu realmente aprecio a experiência do que estou fazendo.", "10. Minhas habilidades correspondem ao desafio do que estou fazendo.", "11. Parece que as coisas acontecem automaticamente.", "12. Tenho clareza sobre o que quero fazer.", "13. Tenho consciência de quão bem estou me saindo.", "14. Não é necessário esforço para manter minha mente no que está acontecendo.", "15. Eu sinto que posso controlar o que estou fazendo.", "16. Eu não me preocupo em como os outros possam estar me avaliando.", "17. A forma como o tempo passa parece diferente do normal.", "18. Eu amo a sensação do que estou fazendo e quero ter essa sensação novamente.", "19. Sinto que sou competente o suficiente para atender as exigências da situação.", "20. Eu faço as coisas automaticamente, sem pensar muito.", "21.  Eu sei o que quero alcançar.", "22. Quando estou envolvido com a atividade, tenho uma boa noção de quão bem estou indo.", "23. Tenho concentração total.", "24. Tenho uma sensação de controle total sobre o que estou fazendo.", "25. Não me preocupo com a opinião dos outros enquanto estou realizando a atividade.", "26. Parece que o tempo passa rápido.", "27. A experiência me faz sentir muito bem.", "28. O desafio e as minhas habilidades estão em um alto nível de igualdade.", "29. Eu faço as coisas espontânea e automaticamente, sem precisar pensar.", "30. Meus objetivos estão claramente definidos.", "31. Pelo progresso da atividade, posso dizer como estou me saindo.", "32. Estou completamente focado na tarefa em questão.", "33. Sinto que tenho controle total das minhas ações.", "34. Não estou preocupado com o que os outros possam estar pensando de mim.", "35. Perco a noção do tempo.", "36. A experiência é extremamente gratificante." };
    private string[] surveyDFS2QuestionsShortPortuguese = new string[] { "1. Sinto que sou competente o suficiente para atender as exigências da situação.", "2. Eu faço as coisas espontânea e automaticamente, sem precisar pensar.", "3.  Tenho clareza sobre o que quero fazer.", "4. Quando estou envolvido com a atividade, tenho uma boa noção de quão bem estou indo.", "5. Estou completamente focado na tarefa em questão.", "6. Tenho uma sensação de controle total sobre o que estou fazendo.", "7. Não estou preocupado com o que os outros possam estar pensando de mim.", "8. A forma como o tempo passa parece diferente do normal.", "9. A experiência é extremamente gratificante." };


    private string[] surveyAnswers;
    private int playerAgreedLongSurvey;//1 means that the player has agreed on filling the long survey. 0 is agreement that he agreed on short
    private int whichSurveyOurScaleOrOtherScale;//0 means that the player will fill out the GOES scale. 1 means that the player will fill the FSS-2 scale. this will also be set in case of DFS-2 and D-GOES
    private String[] surveyQuestionsActualSurvey;//which questions will be displayed for the player, according to the previous ints
    private int pointerArraySurveyQuestions;//these indexes will only update when STORING answers before turning pages of survey. but we'll also use them as pointers to deduct the next/previous questions when turning pages. PAREI AQUI falta testar.
    private int pointerArraySurveyAnswers;
    private TMP_Text [] surveyQuestionTexts;
    private int numberOfQuestionTextsPerPage = 6;//change if you can manage to add more questions to the screen
    [SerializeField] ToggleGroup[] surveyToggleGroups;

    [SerializeField] GameObject buttonBackSurvey;
    [SerializeField] GameObject buttonNextSurvey;
    [SerializeField] GameObject [] toggleGroupsSurveyPanel;
    [SerializeField] Board gameBoard; //it needs to know the game board so it goes to game over after finishing the survey. also, it needs to know if the player will be asked about dispositional flow or state flow. 

    private int stepsInSurvey;//how many survey step levels are there
    private int currentSurveyStepLevel;

    private string inputTextWhyQuit;//the input text the player receives if he quit the game, asking why he quit the game
    [SerializeField] TMP_InputField inputWhyQuitField;
    [SerializeField] GameObject whyQuitPanel;//a simple panel asking why the player quit the game.
    [SerializeField] GameObject wholeSurveyPanel;//we will make this disappear after the player finishes this question, just so we can ask him why he quit game, if that's the case
    [SerializeField] LeanLocalization localizationManager;//this is the manager that will tell us if the survey is in english or portuguese
    [SerializeField] GameObject PanelPleaseAnswerAllTextWarning;// this is the warning that will appear if the player didn't answer the questions in the survey right.  

    private bool playerWillFinishSurveyAfterNextPage;

    public void Awake()
    {
        whichSurveyOurScaleOrOtherScale = 0;//CHANGE THIS ON FINAL VERSION
        //System.Random r = new System.Random();
        //whichSurveyOurScaleOrOtherScale = r.Next(0, 1);
    }


    void OnEnable()
    {
        this.isTheSurveyAboutFlowState = this.gameBoard.IsPlayerBeingAskedAboutStateSurvey();
        this.playerWillFinishSurveyAfterNextPage = false;
        inputTextWhyQuit = "";
        pointerArraySurveyQuestions = 0;
        pointerArraySurveyAnswers = 0;
        this.currentSurveyStepLevel = 1;
        this.playerAgreedLongSurvey = PlayerPrefs.GetInt("playeragreedlongsurvey");
        //Debug.Log("LabelBigSurvey//is the survey about flow state=" + isTheSurveyAboutFlowState);
        string currentLanguage = localizationManager.CurrentLanguage;
        if(currentLanguage == "Portuguese")
        {
            if (isTheSurveyAboutFlowState == true)
            {
                if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsLongPortuguese;
                }
                else if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 1)
                {
                    this.surveyQuestionsActualSurvey = surveyFSS2QuestionsLongPortuguese;
                }
                else if (playerAgreedLongSurvey == 0 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsShortPortuguese;
                }
                else
                {
                    this.surveyQuestionsActualSurvey = surveyFSS2QuestionsShortPortuguese;
                }
            }
            else // the player will be asked about dispositional flow scale
            {
                if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsDispositionalLongPortuguese;
                }
                else if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 1)
                {
                    this.surveyQuestionsActualSurvey = surveyDFS2QuestionsLongPortuguese;
                }
                else if (playerAgreedLongSurvey == 0 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsDispositionalShortPortuguese;
                }
                else
                {
                    this.surveyQuestionsActualSurvey = surveyDFS2QuestionsShortPortuguese;
                }
            }
        }
        else//the survey will be in english
        {
            if (isTheSurveyAboutFlowState == true)
            {
                if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsLong;
                }
                else if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 1)
                {
                    this.surveyQuestionsActualSurvey = surveyFSS2QuestionsLong;
                }
                else if (playerAgreedLongSurvey == 0 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsShort;
                }
                else
                {
                    this.surveyQuestionsActualSurvey = surveyFSS2QuestionsShort;
                }
            }
            else // the player will be asked about dispositional flow scale
            {
                if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsDispositionalLong;
                }
                else if (playerAgreedLongSurvey == 1 && whichSurveyOurScaleOrOtherScale == 1)
                {
                    this.surveyQuestionsActualSurvey = surveyDFS2QuestionsLong;
                }
                else if (playerAgreedLongSurvey == 0 && whichSurveyOurScaleOrOtherScale == 0)
                {
                    this.surveyQuestionsActualSurvey = surveyQuestionsDispositionalShort;
                }
                else
                {
                    this.surveyQuestionsActualSurvey = surveyDFS2QuestionsShort;
                }
            }
        }
        
        

        surveyAnswers = new string[surveyQuestionsActualSurvey.Length];
        //we'll calculate the number of steps in the survey according to the number of questions
        this.stepsInSurvey = (int)Math.Ceiling((double) surveyQuestionsActualSurvey.Length / numberOfQuestionTextsPerPage);
        //we also need to update the label that displays current step of survey
        this.UpdateSurveyProgressText();
        this.surveyQuestionTexts = new TMP_Text[numberOfQuestionTextsPerPage];
        //let's look for all the objects with tags QuestionText(1,2,3...)
        if(this.surveyQuestionTexts == null)
        {
            Debug.Log("LabelBigSurvey//" + "warning: surveyQuestionTExts not instanciated");
        }
        if (this.surveyQuestionsActualSurvey == null)
        {
            Debug.Log("LabelBigSurvey//" + "warning: surveyQuestionsActualSurvey not instanciated");
        }
        //Debug.Log("LabelBigSurvey//surveyQuestionsActualSurvey length=" + surveyQuestionTexts.Length);
        for (int indexSurveyQuestionTexts = 1; indexSurveyQuestionTexts <= this.numberOfQuestionTextsPerPage; indexSurveyQuestionTexts++)
        {
            string tagSurveyQuestionText = "surveyQuestion" + indexSurveyQuestionTexts;
            TMP_Text surveyQuestion = GameObject.FindGameObjectWithTag(tagSurveyQuestionText).GetComponent<TMP_Text>();
            this.surveyQuestionTexts[indexSurveyQuestionTexts - 1] = surveyQuestion;
            int index = indexSurveyQuestionTexts - 1;
            //the only thing that's missing is to update the tmp_text texts of questions with the actual questions
            if (indexSurveyQuestionTexts - 1 < surveyQuestionsActualSurvey.Length)
            {
                this.surveyQuestionTexts[indexSurveyQuestionTexts - 1].text = surveyQuestionsActualSurvey[indexSurveyQuestionTexts - 1];
                //Debug.Log("LabelBigSurvey//surveyQuestionTexts in position=" + index + "; question=" + surveyQuestion.text);
            }
        }

        this.buttonBackSurvey.SetActive(false);
        this.buttonNextSurvey.SetActive(true);
        //Debug.Log("LabelBigSurvey//OnEnable() buttonNextSurvey has TMP_text" + buttonNextSurvey.GetComponent<TMP_Text>());
        if(currentLanguage == "Portuguese")
        {
            this.buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "próximo";
        }
        else
        {
            this.buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "next";
        }

        this.UpdateQuestionsTexts();
        this.ClearValueToggleAnsweredQuestions();
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    private bool IsSurveyOurSurvey()//this returns if the survey being filled is ours or the FSS-2 and equivalent
    {
        if(this.whichSurveyOurScaleOrOtherScale == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
        
    }

    public string GetSurveyInstructionsText()
    {
        string currentLanguage = localizationManager.CurrentLanguage;
        bool isPlayerAskedAboutStateSurvey = this.gameBoard.IsPlayerBeingAskedAboutStateSurvey();
        if (currentLanguage == "Portuguese")
        {
            if (isPlayerAskedAboutStateSurvey && IsSurveyOurSurvey() == true)
            {
                return surveyInstructionsPortuguese[0];
            }
            else if (isPlayerAskedAboutStateSurvey == true && IsSurveyOurSurvey() == false)
            {
                return surveyInstructionsPortuguese[1];
            }
            else if (isPlayerAskedAboutStateSurvey == false && IsSurveyOurSurvey() == true)
            {
                return surveyInstructionsPortuguese[2];
            }
            else if (isPlayerAskedAboutStateSurvey == false && IsSurveyOurSurvey() == false)
            {
                return surveyInstructionsPortuguese[3];
            }
            else
            {
                return "";
            }
        }
        else//the survey instrucctions will be in english
        {
            if (isPlayerAskedAboutStateSurvey && IsSurveyOurSurvey() == true)
            {
                return surveyInstructions[0];
            }
            else if (isPlayerAskedAboutStateSurvey == true && IsSurveyOurSurvey() == false)
            {
                return surveyInstructions[1];
            }
            else if (isPlayerAskedAboutStateSurvey == false && IsSurveyOurSurvey() == true)
            {
                return surveyInstructions[2];
            }
            else if (isPlayerAskedAboutStateSurvey == false && IsSurveyOurSurvey() == false)
            {
                return surveyInstructions[3];
            }
            else
            {
                return "";
            }
        }
    }



    public void GoToNextQuestions()
    {
        //first we gotta see if there are unanswered questons, becaues, it that's so, we wont allow the player to go next.
        bool playerAnsweredAllQuestions = AreQuestionsInPageAnswered();
        if(playerAnsweredAllQuestions == true)
        {
            Debug.Log("LabelBigSurvey//player has indeed answered all questions. going to next questions");
            //we need to first store the answered questions
            StoreAnsweredQuestions(true);
            if (playerWillFinishSurveyAfterNextPage == true)
            {
                PlayerHasFinishedSurvey();
            }
            else
            {
                //now we'll have to update questions for new ones
                UpdateQuestionsTexts();
            }
            //and also update the answers
            UpdateValueToggleAnsweredQuestions();
            this.IncrementSurveyProgressInOne();


            this.buttonBackSurvey.SetActive(true);

            string currentLanguage = localizationManager.CurrentLanguage;
            if (currentSurveyStepLevel >= stepsInSurvey)
            {
                if (currentLanguage == "Portuguese")
                {
                    buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "enviar";
                }
                else
                {
                    buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "finish";
                }

                this.playerWillFinishSurveyAfterNextPage = true;
            }
            else
            {
                if (currentLanguage == "Portuguese")
                {
                    buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "próximo";
                }
                else
                {
                    buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "next";
                }
                this.playerWillFinishSurveyAfterNextPage = false;
            }
        }
        else
        {
            Debug.Log("LabelBigSurvey//player didn't answer all questions. we won't allow him to progress");
            AudioManager sfxManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
            sfxManager.PlaySFX(sfxManager.errorSFX);
            Animator animatorForWarningPlaseFillSurvey = this.PanelPleaseAnswerAllTextWarning.GetComponent<Animator>();
            animatorForWarningPlaseFillSurvey.SetTrigger("surveyNOtAnswered");
        }
        


    }

    private bool AreQuestionsInPageAnswered()
    {
        bool areSurveyQuestionsAnswered = true;
        for (int i = 0; i < numberOfQuestionTextsPerPage; i++)
        {
            TMP_Text textLabelOfQuestion = surveyQuestionTexts[i];
            Toggle toggleAnsweredQuestion = surveyToggleGroups[i].ActiveToggles().FirstOrDefault();
            if (toggleAnsweredQuestion == null && textLabelOfQuestion.isActiveAndEnabled)
            {
                //uh oh! there's an unanswered question!
                areSurveyQuestionsAnswered = false;
            }
        }

        return areSurveyQuestionsAnswered;
    }

    private void PlayerHasFinishedSurvey()
    {
        if (gameBoard.GetDidPlayerQuitGame() == true)
        {
            //player quit game instead of going through game over. let's ask him why
            ShowWhyQuitDialog();

        }
        else
        {
            SubmitSurvey();
        }
    }

    private void StoreAnsweredQuestions(bool goingForward)
    {
        int pointerAnswersBeforeNumberStoring = pointerArraySurveyAnswers;
        int pointerQuestionsBeforeStoring = pointerArraySurveyQuestions;
        //Debug.Log("LabelBigSurvey//storing answered questions. number of questions per page=" + numberOfQuestionTextsPerPage + ";" + "surveyToggleGroups size=" + surveyToggleGroups.Length);
        for (int i = 0; i < numberOfQuestionTextsPerPage; i++)
        {
            Toggle toggleAnsweredQuestion = surveyToggleGroups[i].ActiveToggles().FirstOrDefault();
            if (toggleAnsweredQuestion != null)
            {
                int toggleIndex = GetToggleIndex(toggleAnsweredQuestion, i);
                int answerOfQuestion = toggleIndex + 1;//the toggle goes from 0 to 6, so the answer needs to be increased by one
                //Debug.Log("LabelBigSurvey//storing answered questions. pointerArraySurveyAnswers=" + pointerArraySurveyAnswers);
                surveyAnswers[pointerArraySurveyAnswers] = "" + answerOfQuestion;
                //Debug.Log("SAVED QUESTION" + (pointerArraySurveyAnswers + 1) + "TO BE " + answerOfQuestion);
                /*if(goingForward == true)
                {
                    pointerArraySurveyAnswers++;
                    pointerArraySurveyQuestions++;
                }
                else
                {
                    pointerArraySurveyAnswers--;
                    pointerArraySurveyQuestions--;
                }*/
                pointerArraySurveyAnswers++;
                pointerArraySurveyQuestions++;
                
                if (pointerArraySurveyAnswers >= surveyAnswers.Length || pointerArraySurveyAnswers < 0)
                {
                    //we're out of things to store and the pointer of questions and answers have reached its limit
                    Debug.Log(" LabelBigSurvey//we're out of things to store and the pointer of questions and answers have reached its limit");
                    break;
                }
            }

        }
        if(goingForward == false)
        {
            //we are going backwards, so we have to update the pointers to way back then before they moved to store questions (and even before it!)
            pointerArraySurveyAnswers = pointerAnswersBeforeNumberStoring - numberOfQuestionTextsPerPage;
            pointerArraySurveyQuestions = pointerQuestionsBeforeStoring - numberOfQuestionTextsPerPage;
            Debug.Log("LabelBigSurvey//Going back t storage, now the pointer of questions and answers is=" + pointerArraySurveyAnswers + ";" + pointerArraySurveyQuestions);
        }

        
    }

    

    private void UpdateQuestionsTexts()
    {
       
            for (int i = 0; i < numberOfQuestionTextsPerPage; i++)
            {
                int indexQuestionText = i + pointerArraySurveyAnswers;
                if(indexQuestionText < this.surveyQuestionsActualSurvey.Length)
                {
                    string questionText = surveyQuestionsActualSurvey[indexQuestionText];
                    TMP_Text textLabelOfQuestion = surveyQuestionTexts[i];
                    textLabelOfQuestion.text = questionText;
                    textLabelOfQuestion.enabled = true;
                    toggleGroupsSurveyPanel[i].SetActive(true);
                }
                else
                {
                    //there are no more questions left. some question labels must be hidden
                    TMP_Text textLabelOfQuestion = surveyQuestionTexts[i];
                    textLabelOfQuestion.enabled = false;
                    toggleGroupsSurveyPanel[i].SetActive(false);
                }
            }
        
    }




    

    private int GetToggleIndex(Toggle toggle, int idOfQuestionInScreen)
    {
        // Get all toggles in the ToggleGroup
        Toggle[] allToggles = surveyToggleGroups[idOfQuestionInScreen].GetComponentsInChildren<Toggle>();

        // Find the index of the target toggle in the array
        for (int i = 0; i < allToggles.Length; i++)
        {
            if (allToggles[i] == toggle)
            {
                return i;
            }
        }

        // Toggle not found
        return -1;
    }



    public void IncrementSurveyProgressInOne()
    {
        this.currentSurveyStepLevel = currentSurveyStepLevel + 1;
        UpdateSurveyProgressText();
        //last step: let's just check if the player has reached the end of the survey or not
        Debug.Log("LabelBigSurvey//incrementeSurveyProgressinOne. current index survey answers =" + pointerArraySurveyAnswers);
        
    }

    public void DecrementSurveyProgressInOne()
    {
        this.currentSurveyStepLevel = currentSurveyStepLevel - 1;
        UpdateSurveyProgressText();
        string currentLanguage = localizationManager.CurrentLanguage;
        if (currentLanguage == "Portuguese")
        {
            buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "próximo";
        }
        else
        {
            buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "next";
        }
        this.playerWillFinishSurveyAfterNextPage = false;
    }

    private void UpdateSurveyProgressText()
    {
        TMP_Text textOfProgress = this.GetComponent<TMP_Text>();
        if (textOfProgress != null) 
        {
            textOfProgress.text = currentSurveyStepLevel.ToString() + " / " + this.stepsInSurvey;
            //Debug.Log("LabelBigSurvey//changed text of progress label to " + textOfProgress.text);
        }
        else
        {
            //Debug.Log("LabelBigSurvey//warning: can't get TMP_Text of label survey progress");
        }
    }

    public void GoToQuestionsBefore()
    {
        Debug.Log("LabelBigSurvey//going to questions before");
        //we need to first store the answered questions
        StoreAnsweredQuestions(false);
        //now we'll update the question texts 
        UpdateQuestionsTexts();
        //and we'll also update the toggles of answered questions
        //and also update the answer
        UpdateValueToggleAnsweredQuestions();

        this.DecrementSurveyProgressInOne();
        if (this.currentSurveyStepLevel <= 1)
        {
            this.buttonBackSurvey.SetActive(false);
        }
        else
        {
            this.buttonBackSurvey.SetActive(true);
        }

        string currentLanguage = localizationManager.CurrentLanguage;
        {
            
        }
        if (currentLanguage == "Portuguese")
        {
            buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "próximo";
        }
        else
        {
            buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "next";
        }
        this.playerWillFinishSurveyAfterNextPage = false;
        

    }

    public void ShowWhyQuitDialog()
    {
        this.wholeSurveyPanel.SetActive(false);
        this.whyQuitPanel.SetActive(true);
    }

    public void SetToggleByIndex(int index, int idOfQuestionInScreen)
    {
        // Get all toggles in the ToggleGroup
        Toggle[] allToggles = surveyToggleGroups[idOfQuestionInScreen].GetComponentsInChildren<Toggle>();

        // Ensure the index is within valid range
        if (index >= 0 && index < allToggles.Length)
        {
            // Deactivate all toggles in the group
            surveyToggleGroups[idOfQuestionInScreen].SetAllTogglesOff();

            // Set the desired toggle to be active
            allToggles[index].isOn = true;
        }
        else if (index == -1)
        {
            surveyToggleGroups[idOfQuestionInScreen].SetAllTogglesOff();
            Debug.Log("DeactivateAllTogglesOfQuestion//deactivated answer of toggle" + idOfQuestionInScreen);
        }
        else
        {
            Debug.LogError("Invalid toggle index");
        }
    }

    public void DeactivateAllTogglesOfQuestion(int idOfQuestionInScreen)
    {
        // Get the ToggleGroup
        ToggleGroup toggleGroupToErase = surveyToggleGroups[idOfQuestionInScreen];
        if (toggleGroupToErase != null)
        {
            // Deactivate all toggles in the group
            toggleGroupToErase.SetAllTogglesOff();

            // Explicitly set isOn to false for each Toggle in the group
            Toggle[] toggles = toggleGroupToErase.GetComponentsInChildren<Toggle>(); // Get all Toggles in the group

            foreach (Toggle toggle in toggles)
            {
                toggle.isOn = false;
                Debug.Log("DeactivateAllTogglesOfQuestion//deactivated answer of toggle: " + toggle.name);
            }

            Debug.Log("DeactivateAllTogglesOfQuestion//deactivated answers of toggle group: " + idOfQuestionInScreen);
        }
        else
        {
            Debug.LogError("ToggleGroup at index " + idOfQuestionInScreen + " is null!");
        }
        // Deactivate all toggles in the group
        //surveyToggleGroups[idOfQuestionInScreen].SetAllTogglesOff();
        //Debug.Log("DeactivateAllTogglesOfQuestion//deactivated answer of toggle" + idOfQuestionInScreen);
    }

    private void UpdateValueToggleAnsweredQuestions()
    {
        int pointerJustToUpdateAnswers = pointerArraySurveyAnswers;
        for(int i = 0; i < numberOfQuestionTextsPerPage; i++)
        {
            if(pointerJustToUpdateAnswers >= surveyAnswers.Length)
            {
                break;
            }
            if (surveyAnswers[pointerJustToUpdateAnswers] != null)
            {
                Debug.Log("question in survey already answered. updating toggle index");
                //the question has already been answered, so we have to toggle the answered checkbox
                int answer = int.Parse(surveyAnswers[pointerJustToUpdateAnswers]);
                Debug.Log("previous survey answer=" + answer);
                int answeredToggle = answer - 1;
                Debug.Log("previous survey answer toggle=" + answer);
                SetToggleByIndex(answeredToggle, i);

            }
            else
            {
                Debug.Log("question " + i + "in survey not answered. turning answer to default, which is unanswered");

                //SetToggleByIndex(3, i);//the default answer isthe one in middle
                //now, we don't want the answer to be the default middle, bbut an unanswered state. let's set it to unanswered
                DeactivateAllTogglesOfQuestion(i);

            }
            pointerJustToUpdateAnswers = pointerJustToUpdateAnswers + 1;
        }
        
    }

    private void ClearValueToggleAnsweredQuestions()
    {
        Debug.Log("LabelBigSurveyProgressReport//ClearValueToggleAnsweredQuestions() started"); 
        int pointerJustToUpdateAnswers = pointerArraySurveyAnswers;
        for (int i = 0; i < numberOfQuestionTextsPerPage; i++)
        {
            if (pointerJustToUpdateAnswers >= surveyAnswers.Length)
            {
                break;
            }
            
            Debug.Log("LabelBigSurveyProgressReport//ClearValueToggleAnsweredQuestions() question " + i + "in survey cleared.");


            //we want an unanswered state. let's set it to unanswered
            DeactivateAllTogglesOfQuestion(i);
            pointerJustToUpdateAnswers = pointerJustToUpdateAnswers + 1;
        }

    }


    public void SubmitSurvey()
    {
        //Debug.Log("closing survey and submitting log");
        this.whyQuitPanel.SetActive(false);
        this.wholeSurveyPanel.SetActive(false);
        if (isTheSurveyAboutFlowState == true)
        {
            gameBoard.CreateSurveyLogAndShowGameOver(this.surveyAnswers, this.inputTextWhyQuit, this.whichSurveyOurScaleOrOtherScale);
        }
        else
        {
            gameBoard.CreateDispositionalSurveyAndStartGame(this.surveyAnswers, this.whichSurveyOurScaleOrOtherScale);
        }
        
    }

    public void SubmitSurveyWithWhyQuitMessage()
    {
        if(isTheSurveyAboutFlowState == true)
        {
            this.whyQuitPanel.SetActive(false);
            this.inputTextWhyQuit = inputWhyQuitField.text;
            gameBoard.CreateSurveyLogAndShowGameOver(this.surveyAnswers, this.inputTextWhyQuit, this.whichSurveyOurScaleOrOtherScale);
        }
        

    }
}

