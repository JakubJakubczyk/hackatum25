-- Debug Script for Antigravity App
-- Run this in Script Editor to test automation

tell application "Antigravity"
    activate
end tell

delay 1

tell application "System Events"
    tell process "Antigravity"
        -- 1. Check if we can access the process
        log "Process found: " & (name of window 1)
        
        -- 2. List all menus to verify structure
        set menuNames to name of every menu bar item of menu bar 1
        log "Menu Bar Items: " & (menuNames as string)
        
        -- 3. Check File menu specifically
        if "File" is in menuNames then
            set fileMenuItems to name of every menu item of menu "File" of menu bar 1
            log "File Menu Items: " & (fileMenuItems as string)
            
            -- 4. Try to click New File
            if "New File" is in fileMenuItems then
                log "Clicking New File..."
                click menu item "New File" of menu "File" of menu bar 1
            else if "New" is in fileMenuItems then
                log "Clicking New..."
                click menu item "New" of menu "File" of menu bar 1
            else
                log "Could not find New File or New option"
            end if
        else
            log "Could not find File menu"
        end if
    end tell
end tell
