<?php

declare(strict_types=1);

require_once __DIR__ . '/lib/runtime.php';

netpulse_security_headers('text/html; charset=utf-8');
$metadata = netpulse_metadata();
$primaryNodeUrl = netpulse_environment('NETPULSE_PRIMARY_NODE_URL', '');
$primaryNodeConfigured = filter_var($primaryNodeUrl, FILTER_VALIDATE_URL) !== false
    && str_starts_with($primaryNodeUrl, 'https://');
error_log(json_encode([
    'event' => 'NetPulse.PhpNode.RequestCompleted',
    'path' => '/',
    'statusCode' => 200,
], JSON_UNESCAPED_SLASHES));
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta name="description" content="NetPulse PHP companion status node">
    <title>Status Node · NetPulse Cloud</title>
    <link rel="stylesheet" href="/assets/site.css">
</head>
<body>
    <header class="site-header">
        <a class="brand" href="/" aria-label="NetPulse PHP Status Node home"><span>N</span><strong>NETPULSE<small>PHP NODE</small></strong></a>
        <nav aria-label="Status node routes">
            <a href="/health">Health</a>
            <a href="/version">Version</a>
            <?php if ($primaryNodeConfigured): ?>
                <a href="<?= netpulse_escape($primaryNodeUrl) ?>">Primary node</a>
            <?php endif; ?>
        </nav>
        <div class="live-status"><i></i>LIVE</div>
    </header>

    <main>
        <section class="hero">
            <div>
                <p class="eyebrow">RUNTIME COMPANION / PHP</p>
                <h1>Small node.<br><span>Clear signal.</span></h1>
                <p class="intro">An independently deployed PHP runtime that gives NetPulse Cloud a second, observable service boundary.</p>
                <div class="actions">
                    <a class="button primary" href="/health">Check health</a>
                    <a class="button" href="/version">View version</a>
                </div>
            </div>
            <aside class="status-card" aria-label="Runtime status">
                <div class="status-heading"><i></i> NODE OPERATIONAL</div>
                <dl>
                    <div><dt>Deployment</dt><dd><?= netpulse_escape($metadata['deployment']) ?></dd></div>
                    <div><dt>Version</dt><dd>v<?= netpulse_escape($metadata['version']) ?></dd></div>
                    <div><dt>Build</dt><dd><?= netpulse_escape($metadata['build']) ?></dd></div>
                    <div><dt>Runtime</dt><dd><?= netpulse_escape($metadata['runtime']) ?></dd></div>
                </dl>
            </aside>
        </section>

        <section class="signal-grid" aria-label="Node contracts">
            <article><span>01</span><strong>Independent runtime</strong><p>Deployed separately from the primary ASP.NET application.</p></article>
            <article><span>02</span><strong>Health contract</strong><p>A minimal JSON route for platform and availability checks.</p></article>
            <article><span>03</span><strong>Release identity</strong><p>Visible version, build and deployment metadata.</p></article>
        </section>

        <section class="contract-panel">
            <div>
                <p class="eyebrow">PUBLIC CONTRACTS</p>
                <h2>Two routes.<br>One unambiguous answer.</h2>
            </div>
            <div class="route-list">
                <a href="/health"><code>GET /health</code><span>Service health and UTC check time</span><b>200</b></a>
                <a href="/version"><code>GET /version</code><span>Version, build and PHP runtime</span><b>200</b></a>
            </div>
        </section>
    </main>

    <footer>
        <span>NetPulse PHP Status Node</span>
        <span>Checked <?= netpulse_escape($metadata['checkedAtUtc']) ?></span>
        <span><?= netpulse_escape($metadata['deployment']) ?></span>
    </footer>
</body>
</html>
