<?php

declare(strict_types=1);

$path = parse_url($_SERVER['REQUEST_URI'] ?? '/', PHP_URL_PATH) ?: '/';
$assetRoot = realpath(__DIR__ . '/assets');
if ($assetRoot !== false && str_starts_with($path, '/assets/')) {
    $assetPath = realpath(__DIR__ . $path);
    if ($assetPath !== false
        && str_starts_with($assetPath, $assetRoot . DIRECTORY_SEPARATOR)
        && is_file($assetPath)) {
        return false;
    }
}

if ($path === '/health' || $path === '/health/') {
    require __DIR__ . '/health/index.php';
}

if ($path === '/version' || $path === '/version/') {
    require __DIR__ . '/version/index.php';
}

if ($path === '/') {
    require __DIR__ . '/index.php';
    return true;
}

require_once __DIR__ . '/lib/runtime.php';
netpulse_json([
    'status' => 'Not Found',
    'message' => 'The requested status-node route does not exist.',
], 404);
