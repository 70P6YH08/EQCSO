<?php
    session_start();

    function csrf_token(): string {
        if (empty($_SESSION['csrf_token'])) {
            $_SESSION['csrf_token'] = bin2hex(random_bytes(32));
        }
        return $_SESSION['csrf_token'];
    }

    function csrf_field(): string {
        return '<input type="hidden" name="csrf_token" value="'
            . htmlspecialchars(csrf_token(), ENT_QUOTES, 'UTF-8')
            . '">';
    }

    function verify_csrf(): void {
        $token = $_POST['csrf_token'] ?? '';
        if (!hash_equals($_SESSION['csrf_token'] ?? '', $token)) {
            http_response_code(403);
            die('CSRF token validation failed');
        }
    }

    $host = 'localhost';
    $user = 'lab_security'; 
    $pass = 'lab_security';
    $dbname = 'lab_security';
    $conn = new mysqli($host, $user, $pass, $dbname);

    $dsn = "mysql:host=$host;dbname=$dbname;charset=utf8mb4";
    $pdo = new PDO($dsn, $user, $pass);

    if ($conn->connect_errno) {
        die("Не удалось подключиться к БД: " . $conn->connect_error);
    }
    // Маршрутизация: ?page=login | comments | update-email | logout | home
    $page = isset($_GET['page']) ? $_GET['page'] : 'home';

    // Обработка действий
    if ($_SERVER['REQUEST_METHOD'] === 'POST') {
        verify_csrf();
        if ($page === 'login') {
            $username = $_POST['username'];
            $password = $_POST['password'];
            $query = "SELECT * FROM users WHERE username = '$username' AND password = '$password'";
            $result = $conn->query($query);
            if ($result && $result->num_rows > 0) {
                $username = $result->fetch_object()->username;
                $_SESSION['username'] = $username;
                $login_message = "Добро пожаловать, $username!";
            } else {
                $login_message = "Неверное имя пользователя или пароль.";
            }
        }
        if ($page === 'comments') {
            $username = $_POST['username'];
            $comment = $_POST['comment'];
            $query = "INSERT INTO comments (username, comment) VALUES ('$username','$comment')";
            $conn->query($query);
            header('Location: ?page=comments');
            exit;
        }
        if ($page === 'update-email') {
            $username = $_SESSION['username'];
            $new_email = $_POST['new_email'];
            $query = "UPDATE users SET email = '$new_email' WHERE username ='$username'";
            $result = $conn->query($query);
            if ($result) {
                $update_message = "Email for user $username updated to $new_email";
            }
        }
    }
    if($_SERVER['REQUEST_METHOD'] === 'GET'){
        if ($page === 'comments') {
            if(isset($_GET['search'])){
                $search = '%' . $_GET['search'] . '%';
                $stmt_query = $pdo->prepare("SELECT * FROM comments WHERE comment like :search");
                $stmt_query->execute(['search' => $search]);
                $comments_result = $stmt_query->fetchAll(PDO::FETCH_ASSOC);
            }
            else{
                $stmt_query = $pdo->prepare("SELECT * FROM comments");
                $comments_result = $stmt_query->fetchAll(PDO::FETCH_ASSOC);
            }
            
        }
    }
?>

<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Lab Security — Unified App</title>
    <style>
        body { font-family: Arial, sans-serif; padding: 20px; }
        nav a { margin-right: 10px; }
        form { margin-bottom: 20px; }
        .message { padding: 8px; background: #efefef; border-radius: 4px; margin-bottom: 12px; }
    </style>
</head>
<body>
    <h1>Lab Security</h1>
    <nav>
        <a id="nav_home" href="?page=home">Главная</a>
        <a id="nav_login" href="?page=login">Вход</a>
        <?php if (isset($_SESSION['username'])): ?>
            <a id="nav_comments" href="?page=comments">Комментарии</a>
            <a id="nav_update_email" href="?page=update-email">Обновить email</a>
            <a id="nav_logout" href="?page=logout">Выйти (<?php echo htmlspecialchars($_SESSION['username'], ENT_QUOTES, 'UTF-8');?>)</a>
        <?php endif; ?>
    </nav>
    <hr>
    <?php if ($page === 'home'): ?>
        <h2>Главная</h2>
        <p>Данное приложение демонстрирует применение SQL-инъекций, XSSуязвимостей и уязвимостей авторизации</p>
        <?php if (isset($login_message)): ?><div class="message"><?php echo htmlspecialchars($login_message, ENT_QUOTES, 'UTF-8'); ?></div><?php endif; ?>
        <?php if (isset($update_message)): ?><div class="message"><?php echo htmlspecialchars($update_message, ENT_QUOTES, 'UTF-8'); ?></div><?php endif; ?>
        <h3>Текущий пользователь</h3>
        <p><?php echo isset($_SESSION['username']) ? $_SESSION['username'] : 'Гость'; ?></p>
    <?php elseif ($page === 'login'): ?>
        <h2>Вход</h2>
        <?php if (isset($login_message)): ?><div class="message"><?php echo $login_message; ?></div><?php endif; ?>
        <form method="POST" action="?page=login">
            Логин: <input type="text" name="username"><br>
            Пароль: <input type="password" name="password"><br>
            <input type="submit" value="Login">
        </form>
    <?php elseif ($page === 'comments'): ?>
        <h2>Комментарии</h2>
        <form method="POST" action="?page=comments">
            <?php echo csrf_field(); ?>
            <input type="hidden" name="username" value="<?php echo htmlspecialchars($_SESSION['username'] ?? '', ENT_QUOTES, 'UTF-8'); ?>"><br>
            Комментарий: <textarea name="comment"></textarea><br>
            <input type="submit" value="Отправить">
        </form>
        <h3>Список:</h3>
        <form method="GET">
            <input type="hidden" name="page" value="comments">
            <input type="text" name="search" placeholder="Поиск по тексту комментария" value="<?php echo htmlspecialchars($_GET['search'] ?? '', ENT_QUOTES, 'UTF-8'); ?>">
            <button type="submit">Поиск</button>
        </form>
        <ul>
            <?php foreach ($comments_result as $row): ?>
            <li><strong><?php echo htmlspecialchars($row['username'], ENT_QUOTES, 'UTF-8'); ?>:</strong> <?php echo htmlspecialchars($row['comment'], ENT_QUOTES, 'UTF-8'); ?></li>
            <?php endforeach; ?>
        </ul>
    <?php elseif ($page === 'update-email'): ?>
        <h2>Сменить email</h2>
        <form method="POST" action="?page=update-email">
            <?php echo csrf_field(); ?>
            <label for="new_email">Новый Email:</label>
            <input type="email" id="new_email" name="new_email" required><br>
            <input type="submit" value="Update Email">
        </form>
        <?php if (isset($update_message)): ?><div class="message"><?php echo htmlspecialchars($update_message, ENT_QUOTES, 'UTF-8'); ?></div><?php endif; ?>
        <?php elseif ($page === 'logout'): ?>
        <?php session_destroy(); header('Location: ?page=home'); exit; ?>
    <?php else: ?>
        <h2>Not Found</h2>
        <p>Unknown page.</p>
    <?php endif; ?>
</body>
</html>