<?php

declare(strict_types=1);

require_once __DIR__ . '/lib/runtime.php';

$metadata = netpulse_metadata();
netpulse_json([
    'status' => 'Healthy',
    'service' => $metadata['service'],
    'version' => $metadata['version'],
    'checkedAtUtc' => $metadata['checkedAtUtc'],
]);
