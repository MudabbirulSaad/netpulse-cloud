<?php

declare(strict_types=1);

const NETPULSE_STATUS_VERSION = '0.9.0';

function netpulse_environment(string $name, string $fallback): string
{
    $value = getenv($name);
    if ($value === false) {
        return $fallback;
    }

    $value = trim($value);
    return $value === '' ? $fallback : substr($value, 0, 80);
}

function netpulse_metadata(): array
{
    return [
        'service' => 'NetPulse PHP Status Node',
        'status' => 'Operational',
        'version' => NETPULSE_STATUS_VERSION,
        'build' => netpulse_environment('NETPULSE_BUILD_IDENTIFIER', 'local'),
        'deployment' => netpulse_environment('NETPULSE_DEPLOYMENT_LABEL', 'Local PHP'),
        'runtime' => 'PHP ' . PHP_VERSION,
        'checkedAtUtc' => gmdate('c'),
    ];
}

function netpulse_security_headers(string $contentType): void
{
    header_remove('X-Powered-By');
    header('Content-Type: ' . $contentType);
    header('Cache-Control: no-store');
    header('X-Content-Type-Options: nosniff');
    header('X-Frame-Options: DENY');
    header("Content-Security-Policy: default-src 'self'; style-src 'self'; img-src 'self'; base-uri 'none'; frame-ancestors 'none'");
    header('Referrer-Policy: no-referrer');
    header('Permissions-Policy: camera=(), geolocation=(), microphone=()');

    $forwardedProtocol = strtolower($_SERVER['HTTP_X_FORWARDED_PROTO'] ?? '');
    if ($forwardedProtocol === 'https' || (!empty($_SERVER['HTTPS']) && $_SERVER['HTTPS'] !== 'off')) {
        header('Strict-Transport-Security: max-age=31536000; includeSubDomains');
    }
}

function netpulse_request_path(): string
{
    $path = (string) (parse_url($_SERVER['REQUEST_URI'] ?? '/', PHP_URL_PATH) ?: '/');
    return substr(str_replace(["\r", "\n"], '', $path), 0, 120);
}

function netpulse_json(array $payload, int $statusCode = 200): never
{
    http_response_code($statusCode);
    netpulse_security_headers('application/json; charset=utf-8');
    error_log(json_encode([
        'event' => 'NetPulse.PhpNode.RequestCompleted',
        'path' => netpulse_request_path(),
        'statusCode' => $statusCode,
    ], JSON_UNESCAPED_SLASHES));
    echo json_encode($payload, JSON_PRETTY_PRINT | JSON_UNESCAPED_SLASHES) . PHP_EOL;
    exit;
}

function netpulse_escape(string $value): string
{
    return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}
