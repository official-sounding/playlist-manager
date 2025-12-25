#!/usr/bin/env bash

SCRIPT_DIR=$( cd -- "$( dirname -- "${BASH_SOURCE[0]}" )" &> /dev/null && pwd )


apt-get update
apt-get install ffmpeg

cp "$SCRIPT_DIR/../playlist-manager.service" /etc/systemd/system/playlist-manager.service

systemctl daemon-reload
systemctl enable playlist-manager.service